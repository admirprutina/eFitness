using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class TrainerEntity
    {
        [Key]
        public int TrainerId { get; set; }

        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        public string Specialization { get; set; } = null!;
        public string Experience { get; set; } = null!;
        public string Certificates { get; set; } = null!;
        public string? Education { get; set; }

        public ICollection<ChatMessageEntity> ChatMessages { get; set; } = new List<ChatMessageEntity>();
        public ICollection<TrainerAssignmentEntity> TrainerAssignments { get; set; } = new List<TrainerAssignmentEntity>();
        public ICollection<ReviewEntity> Reviews { get; set; } = new List<ReviewEntity>();
        public ICollection<TrainingPlanEntity> TrainingPlans { get; set; } = new List<TrainingPlanEntity>();
    }
}