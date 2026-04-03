using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class TrainingSessionEntity
    {
        [Key]
        public int SessionId { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int DefaultDurationMinutes { get; set; }

        public ICollection<TrainingPlanSessionEntity> TrainingPlanSessions { get; set; } = new List<TrainingPlanSessionEntity>();
    }
}