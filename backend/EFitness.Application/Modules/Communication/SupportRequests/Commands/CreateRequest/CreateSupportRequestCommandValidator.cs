namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateRequest
{
    public sealed class CreateSupportRequestCommandValidator
        : AbstractValidator<CreateSupportRequestCommand>
    {
        public CreateSupportRequestCommandValidator()
        {
            RuleFor(x => x.Subject)
                .NotEmpty()
                .WithMessage("Subject is required.")
                .MaximumLength(150)
                .WithMessage("Subject must not exceed 150 characters.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description is required.")
                .MaximumLength(2000)
                .WithMessage("Description must not exceed 2000 characters.");
        }
    }
}