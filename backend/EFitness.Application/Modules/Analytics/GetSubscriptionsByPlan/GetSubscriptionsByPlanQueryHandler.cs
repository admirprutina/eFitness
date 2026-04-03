using EFitness.Application.Abstractions;
using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Analytics.GetSubscriptionsByPlan;

public class GetSubscriptionsByPlanQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetSubscriptionsByPlanQuery, List<SubscriptionsByPlanDto>>
{
    public async Task<List<SubscriptionsByPlanDto>> Handle(GetSubscriptionsByPlanQuery request, CancellationToken ct)
    {
        var raw = await ctx.Subscriptions
            .AsNoTracking()
            .Include(s => s.Membership)
            .GroupBy(s => s.Membership.Name)
            .Select(g => new { PlanName = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return raw.Select(x => new SubscriptionsByPlanDto
        {
            PlanName = x.PlanName,
            Count = x.Count
        }).ToList();
    }
}
