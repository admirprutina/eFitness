namespace EFitness.Application.Modules.Memberships.Subscriptions.Update
{
    public sealed record UpdateSubscriptionCommandDto(
        int SubscriptionId,
        int MemberId,
        string MembershipId,
        string SubscriptionType,
        DateTime StartDate,
        DateTime EndDate,
        string Status,
        decimal Amount,
        string? StripeSessionUrl);
}
