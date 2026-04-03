using EFitness.Application.Configuration;
using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Services
{
    public interface IStripeWebhookService
    {
        Task<bool> ProcessWebhookAsync(string json, string signatureHeader, CancellationToken ct);
    }

    public sealed class StripeWebhookService : IStripeWebhookService
    {
        private readonly IAppDbContext _ctx;
        private readonly StripeSettings _stripeSettings;

        public StripeWebhookService(IAppDbContext ctx, IOptions<StripeSettings> stripeSettings)
        {
            _ctx = ctx;
            _stripeSettings = stripeSettings.Value;
        }

        public async Task<bool> ProcessWebhookAsync(string json, string signatureHeader, CancellationToken ct)
        {
            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    signatureHeader,
                    _stripeSettings.WebhookSecret);

                var subscription = stripeEvent.Data.Object as Subscription;

                if (subscription == null)
                {
                    return false;
                }

                switch (stripeEvent.Type)
                {
                    case "customer.subscription.created":
                        await HandleSubscriptionCreated(subscription, ct);
                        break;

                    case "customer.subscription.updated":
                        await HandleSubscriptionUpdated(subscription, ct);
                        break;

                    case "customer.subscription.deleted":
                        await HandleSubscriptionDeleted(subscription, ct);
                        break;

                    case "invoice.paid":
                        await HandleInvoicePaid(stripeEvent.Data.Object as Invoice, ct);
                        break;

                    case "invoice.payment_failed":
                        await HandleInvoicePaymentFailed(stripeEvent.Data.Object as Invoice, ct);
                        break;
                }

                return true;
            }
            catch (StripeException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private async Task HandleSubscriptionCreated(Subscription subscription, CancellationToken ct)
        {
            if (subscription == null || subscription.Items?.Data == null || subscription.Items.Data.Count == 0)
                return;

            var firstItem = subscription.Items.Data[0];

            var stripeSubscription = new StripeSubscriptionEntity
            {
                StripeSubscriptionId_External = subscription.Id,
                StripeCustomerId = subscription.CustomerId,
                StripePriceId = firstItem.Price.Id,
                Status = subscription.Status,
                CurrentPeriodStart = firstItem.CurrentPeriodStart,
                CurrentPeriodEnd = firstItem.CurrentPeriodEnd,
                Amount = firstItem.Price.UnitAmount ?? 0,
                Currency = firstItem.Price.Currency,
                BillingCycleDays = 30
            };

            _ctx.StripeSubscriptions.Add(stripeSubscription);
            await _ctx.SaveChangesAsync(ct);
        }

        private async Task HandleSubscriptionUpdated(Subscription subscription, CancellationToken ct)
        {
            if (subscription == null || subscription.Items?.Data == null || subscription.Items.Data.Count == 0)
                return;

            var stripeSubscription = await _ctx.StripeSubscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId_External == subscription.Id, ct);

            if (stripeSubscription != null)
            {
                stripeSubscription.Status = subscription.Status;
                stripeSubscription.CurrentPeriodEnd = subscription.Items.Data[0].CurrentPeriodEnd;
                stripeSubscription.CancelAtPeriodEnd = subscription.CancelAtPeriodEnd;

                _ctx.StripeSubscriptions.Update(stripeSubscription);
                await _ctx.SaveChangesAsync(ct);
            }
        }

        private async Task HandleSubscriptionDeleted(Subscription subscription, CancellationToken ct)
        {
            if (subscription == null)
                return;

            var stripeSubscription = await _ctx.StripeSubscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId_External == subscription.Id, ct);

            if (stripeSubscription != null)
            {
                stripeSubscription.Status = "canceled";
                stripeSubscription.CancelledAt = DateTime.UtcNow;

                _ctx.StripeSubscriptions.Update(stripeSubscription);
                await _ctx.SaveChangesAsync(ct);
            }
        }

        private async Task HandleInvoicePaid(Invoice invoice, CancellationToken ct)
        {
            if (invoice == null || string.IsNullOrEmpty(invoice.CustomerId))
                return;

            var stripeSubscription = await _ctx.StripeSubscriptions
                .FirstOrDefaultAsync(s => s.StripeCustomerId == invoice.CustomerId, ct);

            if (stripeSubscription != null)
            {
                stripeSubscription.Status = "active";
                _ctx.StripeSubscriptions.Update(stripeSubscription);
                await _ctx.SaveChangesAsync(ct);
            }
        }

        private async Task HandleInvoicePaymentFailed(Invoice invoice, CancellationToken ct)
        {
            if (invoice == null || string.IsNullOrEmpty(invoice.CustomerId))
                return;

            var stripeSubscription = await _ctx.StripeSubscriptions
                .FirstOrDefaultAsync(s => s.StripeCustomerId == invoice.CustomerId, ct);

            if (stripeSubscription != null)
            {
                stripeSubscription.Status = "past_due";
                stripeSubscription.FailureReason = invoice.AttemptCount > 0 ? "Payment failed" : null;
                _ctx.StripeSubscriptions.Update(stripeSubscription);
                await _ctx.SaveChangesAsync(ct);
            }
        }
    }
}
