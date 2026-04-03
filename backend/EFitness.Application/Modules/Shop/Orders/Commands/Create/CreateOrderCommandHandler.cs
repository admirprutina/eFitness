using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;

namespace EFitness.Application.Modules.Shop.Orders.Commands.Create
{
    public class CreateOrderCommandHandler(IAppDbContext ctx)
        : IRequestHandler<CreateOrderCommand, int>
    {
        public async Task<int> Handle(CreateOrderCommand request, CancellationToken ct)
        {
            if (request.Items is null || request.Items.Count == 0)
                throw new ValidationException("At least one order item is required.");

            if (request.Items.Any(i => i.Quantity <= 0))
                throw new ValidationException("Item quantity must be greater than zero.");

            if (request.Items.Any(i => i.Price < 0))
                throw new ValidationException("Item price cannot be negative.");

            bool memberExists = await ctx.Members
                .AnyAsync(m => m.MemberId == request.MemberId, ct);

            if (!memberExists)
                throw new ValidationException("Invalid MemberId.");

            var productIds = request.Items
                .Select(i => i.ProductId)
                .Distinct()
                .ToList();

            var existingProductIds = await ctx.ShopProducts
                .Where(p => productIds.Contains(p.ProductId))
                .Select(p => p.ProductId)
                .ToListAsync(ct);

            var missingProductIds = productIds
                .Except(existingProductIds)
                .ToList();

            if (missingProductIds.Count > 0)
                throw new ValidationException($"Invalid ProductId(s): {string.Join(", ", missingProductIds)}.");

            decimal totalPrice = request.Items.Sum(i => i.Price * i.Quantity);

            var status = string.IsNullOrWhiteSpace(request.Status)
                ? "Pending"
                : request.Status.Trim();

            var orderedAt = request.OrderedAt ?? DateTime.UtcNow;

            var order = new OrderEntity
            {
                MemberId = request.MemberId,
                OrderedAt = orderedAt,
                Status = status,
                TotalPrice = totalPrice,
                Items = request.Items.Select(i => new OrderItemEntity
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            ctx.Orders.Add(order);
            await ctx.SaveChangesAsync(ct);

            return order.OrderId;
        }
    }
}
