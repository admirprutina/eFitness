using EFitness.Application.Configuration;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Services
{
    public interface IStripeCheckoutService
    {
        Task<string> CreateCheckoutSessionAsync(
            int subscriptionId,
            string stripeCustomerId,
            string stripePriceId,
            decimal amount,
            string subscriptionType,
            CancellationToken ct);

        Task<StripeCheckoutSessionDto> GetCheckoutSessionAsync(string sessionId, CancellationToken ct);
    }

    public sealed record StripeCheckoutSessionDto(
        string SessionId,
        string Url,
        string Status,
        string? SubscriptionId,
        decimal Amount);

    public sealed class StripeCheckoutService : IStripeCheckoutService
    {
        private readonly string _successUrl;
        private readonly string _cancelUrl;

        public StripeCheckoutService(IOptions<StripeSettings> stripeSettings)
        {
            _successUrl = "https://yourdomain.com/api/subscriptions/success?session_id={CHECKOUT_SESSION_ID}";
            _cancelUrl = "https://yourdomain.com/api/subscriptions/cancel";
        }

        public async Task<string> CreateCheckoutSessionAsync(
            int subscriptionId,
            string stripeCustomerId,
            string stripePriceId,
            decimal amount,
            string subscriptionType,
            CancellationToken ct)
        {
            var options = new SessionCreateOptions
            {
                Customer = stripeCustomerId,
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Price = stripePriceId,
                        Quantity = 1,
                    },
                },
                Mode = "subscription",
                SuccessUrl = _successUrl,
                CancelUrl = _cancelUrl,
                Metadata = new Dictionary<string, string>
                {
                    { "SubscriptionId", subscriptionId.ToString() },
                    { "SubscriptionType", subscriptionType }
                }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options, cancellationToken: ct);
            return session.Url;
        }

        public async Task<StripeCheckoutSessionDto> GetCheckoutSessionAsync(string sessionId, CancellationToken ct)
        {
            var service = new SessionService();
            var session = await service.GetAsync(sessionId, cancellationToken: ct);

            return new StripeCheckoutSessionDto(
                session.Id,
                session.Url,
                session.Status,
                session.SubscriptionId,
                session.AmountTotal ?? 0);
        }
    }
}
