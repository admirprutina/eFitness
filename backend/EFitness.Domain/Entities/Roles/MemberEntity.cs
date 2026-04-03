using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class MemberEntity
    {
        [Key]
        public int MemberId { get; set; }

        public int UserId { get; set; }
        public UserEntity User { get; set; } = null!;

        public DateTime JoinedAt { get; set; }
        public string TrainingGoal { get; set; } = null!;

        public double? Height { get; set; }
        public double? Weight { get; set; }
        public string? FitnessPreference { get; set; }

        public ICollection<OrderEntity> Orders { get; set; } = new List<OrderEntity>();
        public ICollection<TrainingPlanEntity> TrainingPlans { get; set; } = new List<TrainingPlanEntity>();
        public ICollection<MealPlanEntity> MealPlans { get; set; } = new List<MealPlanEntity>();
        public ICollection<ChatMessageEntity> ChatMessages { get; set; } = new List<ChatMessageEntity>();
        public ICollection<TrainerAssignmentEntity> TrainerAssignments { get; set; } = new List<TrainerAssignmentEntity>();
        public ICollection<SubscriptionEntity> Subscriptions { get; set; } = new List<SubscriptionEntity>();
    }
}