namespace EFitness.Application.Modules.Memberships.Subscriptions.Create
{
    public sealed record CreateSubscriptionCommandDto(
        int SubscriptionId,
        int MemberId,
        string MembershipId,
        string SubscriptionType,
        DateTime StartDate,
        DateTime EndDate,
        string Status,
        decimal Amount,
        string? StripeSubscriptionId,
        string? StripeCustomerId);
}
