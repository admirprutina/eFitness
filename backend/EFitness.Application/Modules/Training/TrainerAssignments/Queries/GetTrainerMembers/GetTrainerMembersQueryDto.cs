namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetTrainerMembers
{
    public sealed class GetTrainerMembersQueryDto
    {
        public int AssignmentId { get; init; }

        public int MemberId { get; init; }

        public string MemberFullName { get; init; } = null!;

        public string Email { get; init; } = null!;

        public DateTime AssignedAt { get; init; }

        public string Status { get; init; } = null!;
    }
}