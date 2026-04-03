namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateReply
{
    public sealed class CreateSupportReplyCommandValidator
        : AbstractValidator<CreateSupportReplyCommand>
    {
        public CreateSupportReplyCommandValidator()
        {
            RuleFor(x => x.SupportRequestId)
                .GreaterThan(0)
                .WithMessage("SupportRequestId must be greater than 0.");

            RuleFor(x => x.Message)
                .NotEmpty()
                .WithMessage("Message is required.")
                .MaximumLength(2000)
                .WithMessage("Message must not exceed 2000 characters.");
        }
    }
}