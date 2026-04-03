using FluentValidation;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Update
{
    public sealed class UpdateSubscriptionCommandValidator : AbstractValidator<UpdateSubscriptionCommand>
    {
        public UpdateSubscriptionCommandValidator()
        {
            RuleFor(x => x.SubscriptionId)
                .GreaterThan(0)
                .WithMessage("SubscriptionId must be greater than 0.");

            RuleFor(x => x.SubscriptionType)
                .NotEmpty()
                .WithMessage("SubscriptionType is required.")
                .Must(x => x.ToLower() == "weekly" || x.ToLower() == "monthly")
                .WithMessage("SubscriptionType must be either 'weekly' or 'monthly'.");

            RuleFor(x => x.NewMembershipId)
                .MinimumLength(1)
                .WithMessage("NewMembershipId must be greater than 0.")
                .When(x => x.NewMembershipId.Length > 0);
        }
    }
}
