using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class TrainingPlanSessionEntity
    {
        [Key]
        public int TrainingPlanSessionId { get; set; }

        public int TrainingPlanId { get; set; }
        public TrainingPlanEntity TrainingPlan { get; set; } = null!;

        public int SessionId { get; set; }
        public TrainingSessionEntity Session { get; set; } = null!;

        public int DayOrder { get; set; }

        public string? Notes { get; set; }
    }
}