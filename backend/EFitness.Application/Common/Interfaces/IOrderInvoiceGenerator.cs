using EFitness.Application.Modules.Shop.Orders.Queries.GenerateInvoice;

namespace EFitness.Application.Common.Interfaces;

public interface IOrderInvoiceGenerator
{
    byte[] Generate(GenerateInvoiceDto dto);
}
