using EFitness.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class ReviewEntity : BaseEntity
    {
        [Key]
        public int ReviewId { get; set; }

        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        public int TrainerId { get; set; }
        public TrainerEntity Trainer { get; set; } = null!;

        public int Rating { get; set; } // 1-5 stars
        public string? Comment { get; set; }
    }
}
