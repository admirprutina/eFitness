namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMembersForAssignment
{
    public sealed class ListMembersForAssignmentQueryDto
    {
        public int MemberId { get; init; }
        public string FullName { get; init; } = null!;
        public string Email { get; init; } = null!;
    }
}
