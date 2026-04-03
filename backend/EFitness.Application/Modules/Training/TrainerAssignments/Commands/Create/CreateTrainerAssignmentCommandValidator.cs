namespace EFitness.Application.Modules.Training.TrainerAssignments.Commands.Create
{
    public sealed class CreateTrainerAssignmentCommandValidator
        : AbstractValidator<CreateTrainerAssignmentCommand>
    {
        public CreateTrainerAssignmentCommandValidator()
        {
            RuleFor(x => x.TrainerId)
                .GreaterThan(0)
                .WithMessage("TrainerId must be greater than 0.");

            RuleFor(x => x.MemberId)
                .GreaterThan(0)
                .WithMessage("MemberId must be greater than 0.");
        }
    }
}