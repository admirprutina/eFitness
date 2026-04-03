namespace EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetByMember
{
    public sealed record GetSubscriptionByMemberQueryDto(
        int SubscriptionId,
        int MemberId,
        string MembershipId,
        string MembershipName,
        decimal MembershipPrice,
        DateTime StartDate,
        DateTime EndDate,
        string Status,
        bool AutoRenew);
}
