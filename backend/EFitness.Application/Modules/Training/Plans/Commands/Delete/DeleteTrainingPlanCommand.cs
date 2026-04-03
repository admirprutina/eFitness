namespace EFitness.Application.Modules.Training.Plans.Commands.Delete
{
    public class DeleteTrainingPlanCommand : IRequest
    {
        public int Id { get; set; }
    }
}