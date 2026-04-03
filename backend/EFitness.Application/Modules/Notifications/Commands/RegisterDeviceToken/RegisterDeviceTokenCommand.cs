namespace EFitness.Application.Modules.Notifications.Commands.RegisterDeviceToken
{
    public record RegisterDeviceTokenCommand(string Token) : IRequest;
}