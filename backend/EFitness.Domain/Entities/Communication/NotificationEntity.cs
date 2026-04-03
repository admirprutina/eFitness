using EFitness.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class NotificationEntity
    {
        [Key]
        public int NotificationId { get; set; }

        
        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
        public DateTime SentAt { get; set; }

        
        public string Status { get; set; } = null!;

        
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }


        public NotificationCategory Category { get; set; }
        public NotificationPriority Priority { get; set; }
        public string? ActionUrl { get; set; }  
    }
}
