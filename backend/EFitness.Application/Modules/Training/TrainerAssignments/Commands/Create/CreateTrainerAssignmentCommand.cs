namespace EFitness.Application.Modules.Training.TrainerAssignments.Commands.Create
{
    public sealed class CreateTrainerAssignmentCommand : IRequest<int>
    {
        public int TrainerId { get; set; }
        public int MemberId { get; set; }
    }
}