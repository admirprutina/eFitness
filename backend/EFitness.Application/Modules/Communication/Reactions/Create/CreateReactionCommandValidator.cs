using FluentValidation;

namespace EFitness.Application.Modules.Communication.Reactions.Create
{
    public sealed class CreateReactionCommandValidator : AbstractValidator<CreateReactionCommand>
    {
        public CreateReactionCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.FeedbackId)
                .GreaterThan(0)
                .WithMessage("FeedbackId must be greater than 0.");

            RuleFor(x => x.ReactionType)
                .NotEmpty()
                .WithMessage("ReactionType is required.")
                .MaximumLength(50)
                .WithMessage("ReactionType must not exceed 50 characters.");
        }
    }
}
