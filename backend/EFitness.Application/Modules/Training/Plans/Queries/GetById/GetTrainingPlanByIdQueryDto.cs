namespace EFitness.Application.Modules.Training.Plans.Queries.GetById
{
    public class GetTrainingPlanByIdQueryDto
    {
        public int TrainingPlanId { get; init; }

        public int MemberId { get; init; }

        public string MemberFullName { get; init; } = null!;

        public int TrainerId { get; init; }

        public string Name { get; init; } = null!;

        public string Description { get; init; } = null!;

        public int DurationDays { get; init; }

        public DateTime CreatedAtUtc { get; init; }

        public IReadOnlyList<GetTrainingPlanByIdSessionDto> Sessions { get; init; } = Array.Empty<GetTrainingPlanByIdSessionDto>();
    }

    public class GetTrainingPlanByIdSessionDto
    {
        public int SessionId { get; init; }

        public string SessionName { get; init; } = null!;

        public string Description { get; init; } = null!;

        public int DefaultDurationMinutes { get; init; }

        public int DayOrder { get; init; }

        public string? Notes { get; init; }
    }
}