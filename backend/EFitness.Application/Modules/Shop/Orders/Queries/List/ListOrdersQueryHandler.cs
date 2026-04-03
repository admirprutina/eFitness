using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Abstractions;
using EFitness.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Orders.Queries.List
{
    public sealed class ListOrdersQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListOrdersQuery, PageResult<ListOrdersQueryDto>>
    {
        public async Task<PageResult<ListOrdersQueryDto>> Handle(
            ListOrdersQuery request,
            CancellationToken ct)
        {
            var q = ctx.Orders.AsNoTracking();

            if (request.MemberId.HasValue)
            {
                q = q.Where(o => o.MemberId == request.MemberId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                var status = request.Status.Trim().ToLower();
                q = q.Where(o => o.Status.ToLower() == status);
            }

            var projectedQuery = q
                .OrderByDescending(o => o.OrderedAt)
                .ThenBy(o => o.OrderId)
                .Select(o => new ListOrdersQueryDto
                {
                    OrderId = o.OrderId,
                    MemberId = o.MemberId,
                    OrderedAt = o.OrderedAt,
                    Status = o.Status,
                    TotalPrice = o.TotalPrice
                });

            return await PageResult<ListOrdersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}
