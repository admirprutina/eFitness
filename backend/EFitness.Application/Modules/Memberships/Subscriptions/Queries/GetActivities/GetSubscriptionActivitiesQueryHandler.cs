using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetActivities
{
    public sealed class GetSubscriptionActivitiesQueryHandler(IAppDbContext ctx)
        : IRequestHandler<GetSubscriptionActivitiesQuery, List<SubscriptionActivityDto>>
    {
        public async Task<List<SubscriptionActivityDto>> Handle(GetSubscriptionActivitiesQuery request, CancellationToken ct)
        {
            var query = ctx.SubscriptionActivities
                .Include(a => a.Member).ThenInclude(m => m.User)
                .AsNoTracking()
                .AsQueryable();

            if (request.MemberId.HasValue)
                query = query.Where(a => a.MemberId == request.MemberId.Value);

            return await query
                .OrderByDescending(a => a.OccurredAt)
                .Select(a => new SubscriptionActivityDto(
                    a.ActivityId,
                    a.SubscriptionId,
                    a.MemberId,
                    a.Member.User.FirstName + " " + a.Member.User.LastName,
                    a.ActivityType,
                    a.Description,
                    a.OccurredAt))
                .ToListAsync(ct);
        }
    }
}
