namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListAvailableMembersForAssignment
{
    public sealed class ListAvailableMembersForAssignmentQueryDto
    {
        public int MemberId { get; init; }

        public string FullName { get; init; } = null!;

        public string Email { get; init; } = null!;
    }
}