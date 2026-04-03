using FluentValidation;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Create
{
    public sealed class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
    {
        public CreateSubscriptionCommandValidator()
        {
            RuleFor(x => x.MemberId)
                .GreaterThan(0)
                .WithMessage("MemberId must be greater than 0.");

            RuleFor(x => x.MembershipId)
                .MinimumLength(1)
                .WithMessage("NewMembershipId must be greater than 0.");

            RuleFor(x => x.SubscriptionType)
                .NotEmpty()
                .WithMessage("SubscriptionType is required.")
                .Must(x => x.ToLower() == "weekly" || x.ToLower() == "monthly")
                .WithMessage("SubscriptionType must be either 'weekly' or 'monthly'.");
        }
    }
}
