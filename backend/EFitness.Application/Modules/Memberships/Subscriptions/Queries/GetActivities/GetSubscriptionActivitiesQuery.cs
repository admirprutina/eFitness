using MediatR;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetActivities
{
    public sealed record GetSubscriptionActivitiesQuery(int? MemberId = null) : IRequest<List<SubscriptionActivityDto>>;
}
