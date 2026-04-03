using EFitness.Application.Abstractions;
using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Analytics.GetOrdersByStatus;

public class GetOrdersByStatusQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetOrdersByStatusQuery, List<OrdersByStatusDto>>
{
    public async Task<List<OrdersByStatusDto>> Handle(GetOrdersByStatusQuery request, CancellationToken ct)
    {
        var raw = await ctx.Orders
            .AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return raw.Select(x => new OrdersByStatusDto
        {
            Status = x.Status,
            Count = x.Count
        }).ToList();
    }
}
