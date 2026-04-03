using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class TrainingPlanEntity
    {
        [Key]
        public int TrainingPlanId { get; set; }

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public int TrainerId { get; set; }
        public TrainerEntity Trainer { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public ICollection<TrainingPlanSessionEntity> TrainingPlanSessions { get; set; } = new List<TrainingPlanSessionEntity>();
    }
}