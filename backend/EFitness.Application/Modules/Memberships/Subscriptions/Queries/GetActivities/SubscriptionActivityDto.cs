namespace EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetActivities
{
    public sealed record SubscriptionActivityDto(
        int ActivityId,
        int SubscriptionId,
        int MemberId,
        string MemberFullName,
        string ActivityType,
        string Description,
        DateTime OccurredAt);
}
