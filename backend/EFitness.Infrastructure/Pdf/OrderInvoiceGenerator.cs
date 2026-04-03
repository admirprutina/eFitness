using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Shop.Orders.Queries.GenerateInvoice;
using EFitness.Infrastructure.Pdf.Templates;
using QuestPDF.Fluent;

namespace EFitness.Infrastructure.Pdf;

public class OrderInvoiceGenerator : IOrderInvoiceGenerator
{
    public byte[] Generate(GenerateInvoiceDto dto)
    {
        var document = new OrderInvoiceDocument(dto);
        return document.GeneratePdf();
    }
}
