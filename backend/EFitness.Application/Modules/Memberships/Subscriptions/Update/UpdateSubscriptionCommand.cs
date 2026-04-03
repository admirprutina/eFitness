using MediatR;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Update
{
    public sealed record UpdateSubscriptionCommand(
        int SubscriptionId,
        string SubscriptionType, // "weekly" or "monthly"
        string? NewMembershipId = null) : IRequest<UpdateSubscriptionCommandDto>;
}
