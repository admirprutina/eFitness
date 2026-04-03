using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class FeedbackEntity
    {
        [Key]
        public int FeedbackId { get; set; }

        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        // Feedback Target - Exactly ONE must be set (Trainer OR Product)
        public int? TrainerId { get; set; }
        public TrainerEntity? Trainer { get; set; }

        public int? ProductId { get; set; }
        public ShopProductEntity? Product { get; set; }

        public int Rating { get; set; }
        public string Comment { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public ICollection<ReactionEntity> Reactions { get; set; } = new List<ReactionEntity>();

        /// <summary>
        /// Validates that exactly one target (Trainer OR Product) is set
        /// </summary>
        public bool HasValidTarget()
        {
            var targetCount = (TrainerId.HasValue ? 1 : 0) + (ProductId.HasValue ? 1 : 0);
            return targetCount == 1;
        }
    }
}
