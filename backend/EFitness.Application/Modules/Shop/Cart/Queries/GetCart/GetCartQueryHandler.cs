using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Cart.Queries.GetCart
{
    public sealed class GetCartQueryHandler(IAppDbContext ctx)
        : IRequestHandler<GetCartQuery, CartDto>
    {
        public async Task<CartDto> Handle(GetCartQuery request, CancellationToken ct)
        {
            var items = await ctx.CartItems
                .Include(c => c.Product).ThenInclude(p => p.Images)
                .AsNoTracking()
                .Where(c => c.MemberId == request.MemberId)
                .ToListAsync(ct);

            var dtos = items.Select(c =>
            {
                var imageUrl = c.Product.Images.FirstOrDefault(i => i.IsPrimary)?.RelativePath
                    ?? c.Product.Images.FirstOrDefault()?.RelativePath;

                return new CartItemDto(
                    c.CartItemId,
                    c.ProductId,
                    c.Product.Name,
                    c.Product.Price,
                    c.Quantity,
                    c.Product.Price * c.Quantity,
                    c.Product.Quantity,
                    imageUrl);
            }).ToList();

            return new CartDto(request.MemberId, dtos, dtos.Sum(d => d.Subtotal));
        }
    }
}
