namespace EFitness.Application.Modules.Notifications.Commands.DeleteSelected
{
    public class DeleteSelectedCommand : IRequest
    {
        public List<int> NotificationIds { get; }

        public DeleteSelectedCommand(List<int> notificationIds)
        {
            NotificationIds = notificationIds;
        }
    }
}