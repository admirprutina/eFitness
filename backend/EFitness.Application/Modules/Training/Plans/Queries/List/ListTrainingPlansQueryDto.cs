namespace EFitness.Application.Modules.Training.Plans.Queries.List
{
    public sealed class ListTrainingPlansQueryDto
    {
        public int TrainingPlanId { get; init; }

        public string Name { get; init; } = null!;

        public string? Description { get; init; }

        public int DurationDays { get; init; }

        public DateTime CreatedAtUtc { get; init; }

        public int MemberId { get; init; }

        public string MemberFullName { get; init; } = null!;

        public int SessionCount { get; init; }
    }
}