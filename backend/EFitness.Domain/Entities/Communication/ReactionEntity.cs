using EFitness.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class ReactionEntity : BaseEntity
    {
        [Key]
        public int ReactionId { get; set; }

        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        public int FeedbackId { get; set; }
        public FeedbackEntity Feedback { get; set; } = null!;

        public string ReactionType { get; set; } = null!;
    }
}
