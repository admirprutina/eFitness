using MediatR;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Create
{
    public sealed record CreateSubscriptionCommand(
        int MemberId,
        string MembershipId, // Stripe Product ID
        string SubscriptionType, // "weekly" or "monthly"
        string? StripePaymentMethodId = null) : IRequest<CreateSubscriptionCommandDto>;
}
