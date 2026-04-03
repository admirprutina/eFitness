using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Update
{
    public sealed class UpdateSubscriptionCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdateSubscriptionCommand, UpdateSubscriptionCommandDto>
    {
        public async Task<UpdateSubscriptionCommandDto> Handle(UpdateSubscriptionCommand request, CancellationToken ct)
        {
            var subscription = await ctx.Subscriptions
                .FirstOrDefaultAsync(s => s.SubscriptionId == request.SubscriptionId, ct)
                ?? throw new NotFoundException("Subscription not found.");

            if (subscription.Status != "active")
            {
                throw new ValidationException("Only active subscriptions can be updated.");
            }

            string membershipId = request.NewMembershipId ?? subscription.MembershipId;

            if (request.NewMembershipId.Length > 0 && request.NewMembershipId != subscription.MembershipId)
            {
                var newMembership = await ctx.Memberships
                    .FirstOrDefaultAsync(m => m.MembershipId == request.NewMembershipId, ct)
                    ?? throw new NotFoundException("New membership not found.");
            }

            var membership = await ctx.Memberships
                .FirstOrDefaultAsync(m => m.MembershipId == membershipId, ct)
                ?? throw new NotFoundException("Membership not found.");

            var newEndDate = request.SubscriptionType.ToLower() == "weekly"
                ? DateTime.UtcNow.AddDays(7)
                : DateTime.UtcNow.AddDays(30);

            var newAmount = CalculateAmount(membership.Price, request.SubscriptionType);

            subscription.MembershipId = membershipId;
            subscription.EndDate = newEndDate;
            subscription.Status = "active";

            ctx.Subscriptions.Update(subscription);
            await ctx.SaveChangesAsync(ct);

            var stripeSessionUrl = GenerateStripeCheckoutUrl(subscription, newAmount);

            return new UpdateSubscriptionCommandDto(
                subscription.SubscriptionId,
                subscription.MemberId,
                subscription.MembershipId,
                request.SubscriptionType,
                subscription.StartDate,
                subscription.EndDate,
                subscription.Status,
                newAmount,
                stripeSessionUrl);
        }

        private decimal CalculateAmount(decimal monthlyPrice, string subscriptionType)
        {
            return subscriptionType.ToLower() == "weekly"
                ? Math.Round(monthlyPrice / 4.33m, 2)
                : monthlyPrice;
        }

        private string GenerateStripeCheckoutUrl(SubscriptionEntity subscription, decimal amount)
        {
            // This is a placeholder URL structure for Stripe Checkout
            // In production, this would call Stripe API to create a checkout session
            // and return the actual session URL
            return $"https://checkout.stripe.com/pay/cs_placeholder_{subscription.SubscriptionId}";
        }
    }
}
