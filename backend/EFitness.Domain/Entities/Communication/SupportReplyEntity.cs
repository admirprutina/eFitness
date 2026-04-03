using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class SupportReplyEntity
    {
        [Key]
        public int SupportReplyId { get; set; }

        public int SupportRequestId { get; set; }
        public SupportRequestEntity SupportRequest { get; set; } = null!;

        public string Message { get; set; } = null!;

        public int SentByUserId { get; set; }
        public UserEntity SentByUser { get; set; } = null!;

        public DateTime SentAt { get; set; }
    }
}