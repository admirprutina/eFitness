namespace EFitness.Application.Modules.Profiles.Commands.Update
{
    public sealed class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
    {
        public UpdateMyProfileCommandValidator()
        {
            RuleFor(x => x.Height)
                .GreaterThan(0)
                .When(x => x.Height.HasValue);

            RuleFor(x => x.Weight)
                .GreaterThan(0)
                .When(x => x.Weight.HasValue);

            RuleFor(x => x.FitnessPreference)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.FitnessPreference));

            RuleFor(x => x.TrainingGoal)
                .MaximumLength(200)
                .When(x => !string.IsNullOrWhiteSpace(x.TrainingGoal));

            RuleFor(x => x.Specialization)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Specialization));

            RuleFor(x => x.Experience)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Experience));

            RuleFor(x => x.Certificates)
                .MaximumLength(300)
                .When(x => !string.IsNullOrWhiteSpace(x.Certificates));

            RuleFor(x => x.Education)
                .MaximumLength(200)
                .When(x => !string.IsNullOrWhiteSpace(x.Education));

            RuleFor(x => x.Position)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Position));

            RuleFor(x => x.Department)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Department));
        }
    }
}