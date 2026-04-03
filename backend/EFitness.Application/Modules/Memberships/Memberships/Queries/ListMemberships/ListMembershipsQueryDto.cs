namespace EFitness.Application.Modules.Memberships.Memberships.Queries.ListMemberships
{
    public sealed record ListMembershipsQueryDto(
        string MembershipId,
        string Name,
        decimal Price,
        int DurationDays,
        string StripePriceId);
}
