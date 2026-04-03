namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMealPlanAssignments
{
    public sealed class ListMealPlanAssignmentsQueryDto
    {
        public int AssignmentId { get; init; }
        public int MemberId { get; init; }
        public string MemberFullName { get; init; } = null!;
        public string MemberEmail { get; init; } = null!;
        public int MealPlanId { get; init; }
        public string MealPlanName { get; init; } = null!;
        public int DurationDays { get; init; }
        public DateTime AssignedAt { get; init; }
        public string Status { get; init; } = null!;
        public string? Notes { get; init; }
    }
}
