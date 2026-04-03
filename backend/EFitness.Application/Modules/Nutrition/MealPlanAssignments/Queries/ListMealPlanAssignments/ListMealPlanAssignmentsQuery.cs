namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMealPlanAssignments
{
    public sealed class ListMealPlanAssignmentsQuery
        : BasePagedQuery<ListMealPlanAssignmentsQueryDto>
    {
        public string? Search { get; init; }
        public string? Status { get; init; }
        public int? MemberId { get; init; }
        public string? SortBy { get; init; }
        public string? SortDir { get; init; }
    }
}
