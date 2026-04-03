namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetMyTrainerMembers
{
    public sealed class GetMyTrainerMembersQueryDto
    {
        public int MemberId { get; init; }

        public string MemberFullName { get; init; } = null!;

        public double? Height { get; init; }

        public double? Weight { get; init; }

        public string TrainingGoal { get; init; } = null!;

        public string? FitnessPreference { get; init; }

        public DateTime AssignedAt { get; init; }
    }
}