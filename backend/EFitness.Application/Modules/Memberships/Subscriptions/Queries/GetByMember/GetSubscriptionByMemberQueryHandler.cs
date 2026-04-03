using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetByMember
{
    public sealed class GetSubscriptionByMemberQueryHandler(IAppDbContext ctx)
        : IRequestHandler<GetSubscriptionByMemberQuery, GetSubscriptionByMemberQueryDto?>
    {
        public async Task<GetSubscriptionByMemberQueryDto?> Handle(GetSubscriptionByMemberQuery request, CancellationToken ct)
        {
            var subscription = await ctx.Subscriptions
                .Include(s => s.Membership)
                .Where(s => s.MemberId == request.MemberId && s.Status != "cancelled")
                .OrderByDescending(s => s.StartDate)
                .Select(s => new GetSubscriptionByMemberQueryDto(
                    s.SubscriptionId,
                    s.MemberId,
                    s.MembershipId,
                    s.Membership.Name,
                    s.Membership.Price,
                    s.StartDate,
                    s.EndDate,
                    s.Status,
                    true))
                .FirstOrDefaultAsync(ct);

            return subscription;
        }
    }
}
