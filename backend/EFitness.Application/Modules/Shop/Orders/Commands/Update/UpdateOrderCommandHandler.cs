using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;

namespace EFitness.Application.Modules.Shop.Orders.Commands.Update
{
    public class UpdateOrderCommandHandler(IAppDbContext ctx)
        : IRequestHandler<UpdateOrderCommand>
    {
        public async Task Handle(UpdateOrderCommand request, CancellationToken ct)
        {
            var order = await ctx.Orders
                .FirstOrDefaultAsync(o => o.OrderId == request.Id, ct);

            if (order is null)
                throw new NotFoundException($"Order with ID={request.Id} not found.");

            if (!string.IsNullOrWhiteSpace(request.Status))
                order.Status = request.Status.Trim();

            if (request.OrderedAt.HasValue)
                order.OrderedAt = request.OrderedAt.Value;

            await ctx.SaveChangesAsync(ct);
        }
    }
}
