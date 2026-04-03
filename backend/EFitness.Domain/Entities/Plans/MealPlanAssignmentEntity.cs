using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class MealPlanAssignmentEntity
    {
        [Key]
        public int AssignmentId { get; set; }

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public int MealPlanId { get; set; }
        public MealPlanEntity MealPlan { get; set; } = null!;

        public DateTime AssignedAt { get; set; }
        public string Status { get; set; } = null!;
        public string? Notes { get; set; }
    }
}
