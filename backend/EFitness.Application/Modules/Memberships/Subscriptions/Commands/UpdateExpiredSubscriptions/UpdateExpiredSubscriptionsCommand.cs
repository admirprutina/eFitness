using MediatR;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Commands.UpdateExpiredSubscriptions
{
    public sealed record UpdateExpiredSubscriptionsCommand : IRequest<UpdateExpiredSubscriptionsCommandDto>;
}
