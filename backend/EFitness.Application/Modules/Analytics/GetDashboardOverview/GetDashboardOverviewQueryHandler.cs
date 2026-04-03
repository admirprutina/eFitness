using EFitness.Application.Abstractions;
using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Analytics.GetDashboardOverview;

public class GetDashboardOverviewQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetDashboardOverviewQuery, DashboardOverviewDto>
{
    public async Task<DashboardOverviewDto> Handle(GetDashboardOverviewQuery request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var totalOrders = await ctx.Orders.CountAsync(ct);
        var totalRevenue = await ctx.Orders.SumAsync(o => o.TotalPrice, ct);
        var activeSubscriptions = await ctx.Subscriptions.CountAsync(s => s.Status == "Active", ct);
        var totalMembers = await ctx.Members.CountAsync(ct);
        var ordersThisMonth = await ctx.Orders.CountAsync(o => o.OrderedAt >= monthStart, ct);
        var revenueThisMonth = await ctx.Orders
            .Where(o => o.OrderedAt >= monthStart)
            .SumAsync(o => o.TotalPrice, ct);

        return new DashboardOverviewDto
        {
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            ActiveSubscriptions = activeSubscriptions,
            TotalMembers = totalMembers,
            OrdersThisMonth = ordersThisMonth,
            RevenueThisMonth = revenueThisMonth
        };
    }
}
