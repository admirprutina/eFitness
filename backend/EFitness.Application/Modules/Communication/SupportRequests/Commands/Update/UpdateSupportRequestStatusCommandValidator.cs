namespace EFitness.Application.Modules.Communication.SupportRequests.Commands.Update
{
    public sealed class UpdateSupportRequestStatusCommandValidator
        : AbstractValidator<UpdateSupportRequestStatusCommand>
    {
        public UpdateSupportRequestStatusCommandValidator()
        {
            RuleFor(x => x.SupportRequestId)
                .GreaterThan(0)
                .WithMessage("SupportRequestId must be greater than 0.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid support request status.");
        }
    }
}