using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Orders.Queries.GetById
{
    public class GetOrderByIdQueryHandler(IAppDbContext ctx)
        : IRequestHandler<GetOrderByIdQuery, GetOrderByIdQueryDto>
    {
        public async Task<GetOrderByIdQueryDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
        {
            var dto = await ctx.Orders
                .Where(o => o.OrderId == request.Id)
                .Select(o => new GetOrderByIdQueryDto
                {
                    OrderId = o.OrderId,
                    MemberId = o.MemberId,
                    OrderedAt = o.OrderedAt,
                    Status = o.Status,
                    TotalPrice = o.TotalPrice,
                    Items = o.Items
                        .Select(i => new OrderItemDto
                        {
                            OrderItemId = i.OrderItemId,
                            ProductId = i.ProductId,
                            ProductName = i.Product.Name,
                            Quantity = i.Quantity,
                            Price = i.Price
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(ct);

            if (dto is null)
                throw new NotFoundException($"Order with ID={request.Id} not found.");

            return dto;
        }
    }
}
