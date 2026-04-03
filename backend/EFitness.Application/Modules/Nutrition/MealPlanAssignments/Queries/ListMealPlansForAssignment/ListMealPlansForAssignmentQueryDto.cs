namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMealPlansForAssignment
{
    public sealed class ListMealPlansForAssignmentQueryDto
    {
        public int MealPlanId { get; init; }
        public string Name { get; init; } = null!;
        public string Description { get; init; } = null!;
        public int DurationDays { get; init; }
    }
}
