using MediatR;

namespace EFitness.Application.Modules.Notifications.Commands.SendToToken
{
    public sealed record SendNotificationToTokenCommand(string Token, string Title, string Body) : IRequest;
}
