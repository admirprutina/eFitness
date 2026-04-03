namespace EFitness.Application.Modules.Training.Plans.Commands.Update
{
    public class UpdateTrainingPlanCommand : IRequest
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }

        public List<UpdateTrainingPlanSessionItemDto> Sessions { get; set; } = new();
    }

    public class UpdateTrainingPlanSessionItemDto
    {
        public int SessionId { get; set; }

        public int DayOrder { get; set; }

        public string? Notes { get; set; }
    }
}