namespace EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.List
{
    public sealed class ListMemberTrainingPlansQueryDto
    {
        public int TrainingPlanId { get; init; }
        public string Name { get; init; } = null!;
        public string TrainerName { get; init; } = null!;
        public int DurationDays { get; init; }
        public int SessionsCount { get; init; }
    }
}