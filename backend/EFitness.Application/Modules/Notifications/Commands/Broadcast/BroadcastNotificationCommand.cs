using MediatR;

namespace EFitness.Application.Modules.Notifications.Commands.Broadcast
{
    public sealed record BroadcastNotificationCommand(string Title, string Body) : IRequest;
}
