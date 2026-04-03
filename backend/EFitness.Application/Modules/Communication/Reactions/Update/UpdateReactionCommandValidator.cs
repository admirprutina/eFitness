using FluentValidation;

namespace EFitness.Application.Modules.Communication.Reactions.Update
{
    public sealed class UpdateReactionCommandValidator : AbstractValidator<UpdateReactionCommand>
    {
        public UpdateReactionCommandValidator()
        {
            RuleFor(x => x.ReactionId)
                .GreaterThan(0)
                .WithMessage("ReactionId must be greater than 0.");

            RuleFor(x => x.ReactionType)
                .NotEmpty()
                .WithMessage("ReactionType is required.")
                .MaximumLength(50)
                .WithMessage("ReactionType must not exceed 50 characters.");
        }
    }
}
