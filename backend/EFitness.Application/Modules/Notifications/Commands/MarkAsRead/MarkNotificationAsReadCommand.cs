namespace EFitness.Application.Modules.Notifications.Commands.MarkAsRead
{
    public sealed record MarkNotificationAsReadCommand(int NotificationId) : IRequest;
}
