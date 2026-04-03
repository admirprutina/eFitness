using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Cart.Commands.AddToCart
{
    public sealed class AddToCartCommandHandler(IAppDbContext ctx)
        : IRequestHandler<AddToCartCommand, Unit>
    {
        public async Task<Unit> Handle(AddToCartCommand request, CancellationToken ct)
        {
            var product = await ctx.ShopProducts
                .FirstOrDefaultAsync(p => p.ProductId == request.ProductId, ct)
                ?? throw new NotFoundException("Product not found.");

            if (product.Quantity <= 0)
                throw new BusinessRuleException("OUT_OF_STOCK", "Product is out of stock.");

            if (request.Quantity <= 0)
                throw new BusinessRuleException("INVALID_QTY", "Quantity must be greater than zero.");

            var existing = await ctx.CartItems
                .FirstOrDefaultAsync(c => c.MemberId == request.MemberId && c.ProductId == request.ProductId, ct);

            if (existing != null)
            {
                existing.Quantity += request.Quantity;
            }
            else
            {
                ctx.CartItems.Add(new CartItemEntity
                {
                    MemberId = request.MemberId,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    AddedAt = DateTime.UtcNow
                });
            }

            await ctx.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
