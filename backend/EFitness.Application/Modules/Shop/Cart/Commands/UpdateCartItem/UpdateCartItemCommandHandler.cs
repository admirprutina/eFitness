using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Cart.Commands.UpdateCartItem
{
    public sealed class UpdateCartItemCommandHandler(IAppDbContext ctx)
        : IRequestHandler<UpdateCartItemCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateCartItemCommand request, CancellationToken ct)
        {
            var item = await ctx.CartItems
                .FirstOrDefaultAsync(c => c.MemberId == request.MemberId && c.ProductId == request.ProductId, ct)
                ?? throw new NotFoundException("Cart item not found.");

            if (request.Quantity <= 0)
                ctx.CartItems.Remove(item);
            else
                item.Quantity = request.Quantity;

            await ctx.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
