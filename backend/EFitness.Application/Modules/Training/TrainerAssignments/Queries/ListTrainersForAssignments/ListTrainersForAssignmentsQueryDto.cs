namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListTrainers
{
    public sealed class ListTrainersForAssignmentsQueryDto
    {
        public int TrainerId { get; init; }

        public string FullName { get; init; } = null!;

        public string Email { get; init; } = null!;

        public string Specialization { get; init; } = null!;

        public int ActiveMembersCount { get; init; }
    }
}