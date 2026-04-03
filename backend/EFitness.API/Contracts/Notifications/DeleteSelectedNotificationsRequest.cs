namespace EFitness.API.Contracts.Notifications
{
    public class DeleteSelectedNotificationsRequest
    {
        public List<int> NotificationIds { get; set; } = new();
    }
}