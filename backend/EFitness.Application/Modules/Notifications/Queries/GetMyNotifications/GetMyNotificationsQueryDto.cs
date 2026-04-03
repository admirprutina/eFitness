namespace EFitness.Application.Modules.Notifications.Queries.GetMyNotifications
{
    public class GetMyNotificationsQueryDto
    {
        public int NotificationId { get; set; }

        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }

        
        public string? Category { get; set; }
        public string? Priority { get; set; }
        public string? ActionUrl { get; set; }
    }
}
