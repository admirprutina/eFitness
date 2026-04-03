namespace EFitness.Application.Modules.Training.Plans.Commands.Update
{
    public sealed class UpdateTrainingPlanCommandValidator : AbstractValidator<UpdateTrainingPlanCommand>
    {
        public UpdateTrainingPlanCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.MemberId)
                .GreaterThan(0).WithMessage("MemberId must be greater than 0.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name must be at most 100 characters.")
                .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Name is required.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(2000).WithMessage("Description must be at most 2000 characters.")
                .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Description is required.");

            RuleFor(x => x.DurationDays)
                .GreaterThan(0).WithMessage("DurationDays must be greater than 0.")
                .LessThanOrEqualTo(365).WithMessage("DurationDays must be less than or equal to 365.");

            RuleFor(x => x.Sessions)
                .NotNull().WithMessage("Sessions are required.")
                .Must(x => x.Count > 0).WithMessage("At least one session is required.");

            RuleForEach(x => x.Sessions)
                .SetValidator(new UpdateTrainingPlanSessionItemDtoValidator());
        }
    }

    public sealed class UpdateTrainingPlanSessionItemDtoValidator : AbstractValidator<UpdateTrainingPlanSessionItemDto>
    {
        public UpdateTrainingPlanSessionItemDtoValidator()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0).WithMessage("SessionId must be greater than 0.");

            RuleFor(x => x.DayOrder)
                .GreaterThan(0).WithMessage("DayOrder must be greater than 0.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must be at most 500 characters.")
                .When(x => x.Notes != null);
        }
    }
}