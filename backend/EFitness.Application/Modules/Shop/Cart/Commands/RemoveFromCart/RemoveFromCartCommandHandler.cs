using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Cart.Commands.RemoveFromCart
{
    public sealed class RemoveFromCartCommandHandler(IAppDbContext ctx)
        : IRequestHandler<RemoveFromCartCommand, Unit>
    {
        public async Task<Unit> Handle(RemoveFromCartCommand request, CancellationToken ct)
        {
            var item = await ctx.CartItems
                .FirstOrDefaultAsync(c => c.MemberId == request.MemberId && c.ProductId == request.ProductId, ct)
                ?? throw new NotFoundException("Cart item not found.");

            ctx.CartItems.Remove(item);
            await ctx.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
