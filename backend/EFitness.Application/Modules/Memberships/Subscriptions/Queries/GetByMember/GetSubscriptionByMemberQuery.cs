using MediatR;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetByMember
{
    public sealed record GetSubscriptionByMemberQuery(int MemberId) : IRequest<GetSubscriptionByMemberQueryDto?>;
}
