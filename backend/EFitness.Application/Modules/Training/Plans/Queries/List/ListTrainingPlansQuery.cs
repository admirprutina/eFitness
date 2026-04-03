namespace EFitness.Application.Modules.Training.Plans.Queries.List
{
    public sealed class ListTrainingPlansQuery : BasePagedQuery<ListTrainingPlansQueryDto>
    {
        public string? Search { get; init; }

        public int? MemberId { get; init; }

        public int? SessionId { get; init; }

        public int? MinDurationDays { get; init; }

        public int? MaxDurationDays { get; init; }

        public string? SortBy { get; init; }

        public string? SortDir { get; init; }
    }
}