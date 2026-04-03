using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;

namespace EFitness.Application.Modules.Shop.Orders.Commands.Delete
{
    public class DeleteOrderCommandHandler(IAppDbContext ctx)
        : IRequestHandler<DeleteOrderCommand>
    {
        public async Task Handle(DeleteOrderCommand request, CancellationToken ct)
        {
            var order = await ctx.Orders
                .FirstOrDefaultAsync(o => o.OrderId == request.Id, ct);

            if (order is null)
                throw new NotFoundException($"Order with ID={request.Id} not found.");

            ctx.Orders.Remove(order);
            await ctx.SaveChangesAsync(ct);
        }
    }
}
