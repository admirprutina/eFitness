namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListTrainers
{
    public sealed class ListTrainersForAssignmentsQuery
        : BasePagedQuery<ListTrainersForAssignmentsQueryDto>
    {
        public string? Search { get; init; }

        public string? SortBy { get; init; }

        public string? SortDir { get; init; }
    }
}