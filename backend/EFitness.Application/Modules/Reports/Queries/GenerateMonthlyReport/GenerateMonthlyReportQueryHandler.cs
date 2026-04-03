using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Reports.Queries.GenerateMonthlyReport;

public class GenerateMonthlyReportQueryHandler(IAppDbContext ctx, IMonthlyReportGenerator generator)
    : IRequestHandler<GenerateMonthlyReportQuery, byte[]>
{
    public async Task<byte[]> Handle(GenerateMonthlyReportQuery request, CancellationToken ct)
    {
        if (request.Month < 1 || request.Month > 12)
            throw new BusinessRuleException("INVALID_MONTH", "Month must be between 1 and 12.");

        if (request.Year < 2000 || request.Year > DateTime.UtcNow.Year + 1)
            throw new BusinessRuleException("INVALID_YEAR", "Invalid year.");

        var start = new DateTime(request.Year, request.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var orders = await ctx.Orders
            .AsNoTracking()
            .Where(o => o.OrderedAt >= start && o.OrderedAt < end)
            .Include(o => o.Member)
                .ThenInclude(m => m.User)
            .OrderBy(o => o.OrderedAt)
            .ToListAsync(ct);

        var subscriptions = await ctx.Subscriptions
            .AsNoTracking()
            .Where(s => s.StartDate >= start && s.StartDate < end)
            .Include(s => s.Member)
                .ThenInclude(m => m.User)
            .Include(s => s.Membership)
            .OrderBy(s => s.StartDate)
            .ToListAsync(ct);

        var dto = new MonthlyReportDto
        {
            Year = request.Year,
            Month = request.Month,
            TotalOrders = orders.Count,
            TotalOrderRevenue = orders.Sum(o => o.TotalPrice),
            TotalNewSubscriptions = subscriptions.Count,
            Orders = orders.Select(o => new ReportOrderRowDto
            {
                OrderId = o.OrderId,
                MemberName = $"{o.Member.User.FirstName} {o.Member.User.LastName}",
                OrderedAt = o.OrderedAt,
                Status = o.Status,
                TotalPrice = o.TotalPrice
            }).ToList(),
            Subscriptions = subscriptions.Select(s => new ReportSubscriptionRowDto
            {
                MemberName = $"{s.Member.User.FirstName} {s.Member.User.LastName}",
                MembershipName = s.Membership.Name,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                Status = s.Status
            }).ToList()
        };

        return generator.Generate(dto);
    }
}
