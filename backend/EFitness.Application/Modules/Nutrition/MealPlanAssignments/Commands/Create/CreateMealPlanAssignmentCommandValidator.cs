namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Commands.Create
{
    public sealed class CreateMealPlanAssignmentCommandValidator
        : AbstractValidator<CreateMealPlanAssignmentCommand>
    {
        public CreateMealPlanAssignmentCommandValidator()
        {
            RuleFor(x => x.MemberId)
                .GreaterThan(0)
                .WithMessage("MemberId must be greater than 0.");

            RuleFor(x => x.MealPlanId)
                .GreaterThan(0)
                .WithMessage("MealPlanId must be greater than 0.");

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes cannot exceed 500 characters.");
        }
    }
}
