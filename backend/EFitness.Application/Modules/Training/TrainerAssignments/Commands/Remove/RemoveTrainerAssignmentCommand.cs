namespace EFitness.Application.Modules.Training.TrainerAssignments.Commands.Remove
{
    public sealed class RemoveTrainerAssignmentCommand : IRequest
    {
        public int Id { get; set; }
    }
}