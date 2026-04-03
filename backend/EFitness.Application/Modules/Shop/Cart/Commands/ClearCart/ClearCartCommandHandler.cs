using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Cart.Commands.ClearCart
{
    public sealed class ClearCartCommandHandler(IAppDbContext ctx)
        : IRequestHandler<ClearCartCommand, Unit>
    {
        public async Task<Unit> Handle(ClearCartCommand request, CancellationToken ct)
        {
            var items = await ctx.CartItems
                .Where(c => c.MemberId == request.MemberId)
                .ToListAsync(ct);

            ctx.CartItems.RemoveRange(items);
            await ctx.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
