namespace EFitness.Application.Modules.Training.Plans.Commands.Create
{
    public class CreateTrainingPlanCommand : IRequest<int>
    {
        public int MemberId { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }

        public List<CreateTrainingPlanSessionItemDto> Sessions { get; set; } = new();
    }

    public class CreateTrainingPlanSessionItemDto
    {
        public int SessionId { get; set; }

        public int DayOrder { get; set; }

        public string? Notes { get; set; }
    }
}