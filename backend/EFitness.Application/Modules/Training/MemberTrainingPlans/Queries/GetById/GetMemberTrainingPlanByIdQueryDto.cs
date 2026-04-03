namespace EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.GetById
{
    public sealed class GetMemberTrainingPlanByIdQueryDto
    {
        public int TrainingPlanId { get; init; }
        public string Name { get; init; } = null!;
        public string Description { get; init; } = null!;
        public int DurationDays { get; init; }
        public string TrainerName { get; init; } = null!;
        public IReadOnlyList<GetMemberTrainingPlanByIdSessionDto> Sessions { get; init; } = [];
    }

    public sealed class GetMemberTrainingPlanByIdSessionDto
    {
        public int TrainingPlanSessionId { get; init; }
        public int SessionId { get; init; }
        public string Name { get; init; } = null!;
        public string Description { get; init; } = null!;
        public int DefaultDurationMinutes { get; init; }
        public int DayOrder { get; init; }
        public string? Notes { get; init; }
    }
}