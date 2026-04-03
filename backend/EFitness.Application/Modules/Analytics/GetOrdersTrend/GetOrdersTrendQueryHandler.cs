using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Analytics.GetOrdersTrend;

public class GetOrdersTrendQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetOrdersTrendQuery, List<RevenueByDayDto>>
{
    public async Task<List<RevenueByDayDto>> Handle(GetOrdersTrendQuery request, CancellationToken ct)
    {
        if (request.Month < 1 || request.Month > 12)
            throw new BusinessRuleException("INVALID_MONTH", "Month must be between 1 and 12.");

        var start = new DateTime(request.Year, request.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var raw = await ctx.Orders
            .AsNoTracking()
            .Where(o => o.OrderedAt >= start && o.OrderedAt < end)
            .GroupBy(o => o.OrderedAt.Date)
            .Select(g => new
            {
                Date = g.Key,
                OrderCount = g.Count(),
                Revenue = g.Sum(o => o.TotalPrice)
            })
            .OrderBy(x => x.Date)
            .ToListAsync(ct);

        return raw.Select(x => new RevenueByDayDto
        {
            Date = x.Date.ToString("yyyy-MM-dd"),
            OrderCount = x.OrderCount,
            Revenue = x.Revenue
        }).ToList();
    }
}
