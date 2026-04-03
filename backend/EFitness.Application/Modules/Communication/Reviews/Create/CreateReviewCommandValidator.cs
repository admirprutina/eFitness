using FluentValidation;

namespace EFitness.Application.Modules.Communication.Reviews.Create
{
    public sealed class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
    {
        public CreateReviewCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.TrainerId)
                .GreaterThan(0)
                .WithMessage("TrainerId must be greater than 0.");

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5)
                .WithMessage("Rating must be between 1 and 5.");

            RuleFor(x => x.Comment)
                .MaximumLength(500)
                .WithMessage("Comment must not exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Comment));
        }
    }
}
