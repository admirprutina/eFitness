using MediatR;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Commands.CancelSubscription
{
    public sealed record CancelSubscriptionCommand(int SubscriptionId) : IRequest<CancelSubscriptionCommandDto>;
}
