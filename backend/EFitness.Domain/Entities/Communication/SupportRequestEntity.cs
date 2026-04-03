using EFitness.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class SupportRequestEntity
    {
        [Key]
        public int SupportRequestId { get; set; }

        public string Subject { get; set; } = null!;

        public string Description { get; set; } = null!;

        public SupportRequestStatus Status { get; set; }

        public int CreatedByUserId { get; set; }
        public UserEntity CreatedByUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public ICollection<SupportReplyEntity> Replies { get; set; } = new List<SupportReplyEntity>();
    }
}