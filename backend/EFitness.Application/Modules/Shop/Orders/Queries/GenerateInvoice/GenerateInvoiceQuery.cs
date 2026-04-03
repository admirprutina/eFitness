using MediatR;

namespace EFitness.Application.Modules.Shop.Orders.Queries.GenerateInvoice;

public record GenerateInvoiceQuery(int OrderId, int RequestingUserId, string RequestingRole) : IRequest<byte[]>;
