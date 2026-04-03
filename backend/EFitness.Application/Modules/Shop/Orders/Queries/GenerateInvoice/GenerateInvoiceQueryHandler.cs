using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Shop.Orders.Queries.GenerateInvoice;

public class GenerateInvoiceQueryHandler(IAppDbContext ctx, IOrderInvoiceGenerator generator)
    : IRequestHandler<GenerateInvoiceQuery, byte[]>
{
    public async Task<byte[]> Handle(GenerateInvoiceQuery request, CancellationToken ct)
    {
        var order = await ctx.Orders
            .AsNoTracking()
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .Include(o => o.Member)
                .ThenInclude(m => m.User)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == request.OrderId, ct);

        if (order is null)
            throw new NotFoundException($"Order with ID={request.OrderId} not found.");

        // Members may only download invoices for their own orders
        if (request.RequestingRole == "Member")
        {
            var member = await ctx.Members
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.UserId == request.RequestingUserId, ct);

            if (member is null || member.MemberId != order.MemberId)
                throw new BusinessRuleException("UNAUTHORIZED", "You are not authorized to download this invoice.");
        }

        var payment = order.Payments.OrderByDescending(p => p.PaymentDate).FirstOrDefault();

        var dto = new GenerateInvoiceDto
        {
            OrderId = order.OrderId,
            OrderedAt = order.OrderedAt,
            MemberFullName = $"{order.Member.User.FirstName} {order.Member.User.LastName}",
            MemberEmail = order.Member.User.Email,
            TotalPrice = order.TotalPrice,
            PaymentMethod = payment?.PaymentMethod ?? "N/A",
            PaymentDate = payment?.PaymentDate,
            Items = order.Items.Select(i => new InvoiceLineItemDto
            {
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                UnitPrice = i.Price
            }).ToList()
        };

        return generator.Generate(dto);
    }
}
