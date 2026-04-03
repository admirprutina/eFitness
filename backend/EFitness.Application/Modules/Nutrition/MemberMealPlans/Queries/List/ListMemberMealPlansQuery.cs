namespace EFitness.Application.Modules.Nutrition.MemberMealPlans.Queries.List
{
    public sealed class ListMemberMealPlansQuery
        : BasePagedQuery<ListMemberMealPlansQueryDto>
    {
        public string? Search { get; init; }
        public string? Status { get; init; }
        public DateTime? AssignedFrom { get; init; }
        public string? SortBy { get; init; }
        public string? SortDir { get; init; }
    }
}
