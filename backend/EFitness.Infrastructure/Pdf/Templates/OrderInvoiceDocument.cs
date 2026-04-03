using EFitness.Application.Modules.Shop.Orders.Queries.GenerateInvoice;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EFitness.Infrastructure.Pdf.Templates;

public class OrderInvoiceDocument(GenerateInvoiceDto dto) : IDocument
{
    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("EFitness").Bold().FontSize(22).FontColor(Colors.Blue.Darken2);
                col.Item().Text("Fitness Management Platform").FontSize(10).FontColor(Colors.Grey.Darken1);
            });

            row.ConstantItem(180).Column(col =>
            {
                col.Item().AlignRight().Text("INVOICE").Bold().FontSize(18).FontColor(Colors.Grey.Darken3);
                col.Item().AlignRight().Text($"# {dto.OrderId:D6}").FontSize(11);
                col.Item().AlignRight().Text($"Date: {dto.OrderedAt:dd MMM yyyy}").FontColor(Colors.Grey.Darken1);
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.PaddingTop(20).Column(col =>
        {
            // Bill To section
            col.Item().Background(Colors.Grey.Lighten3).Padding(10).Column(inner =>
            {
                inner.Item().Text("Bill To").Bold().FontSize(11);
                inner.Item().PaddingTop(4).Text(dto.MemberFullName).FontSize(11);
                inner.Item().Text(dto.MemberEmail).FontColor(Colors.Grey.Darken2);
            });

            col.Item().PaddingTop(20).Element(ComposeItemsTable);

            col.Item().PaddingTop(10).AlignRight().Column(totals =>
            {
                totals.Item().Row(row =>
                {
                    row.RelativeItem();
                    row.ConstantItem(160).BorderTop(1).BorderColor(Colors.Grey.Lighten1).PaddingTop(6).Row(innerRow =>
                    {
                        innerRow.RelativeItem().Text("Total").Bold().FontSize(11);
                        innerRow.ConstantItem(80).AlignRight().Text($"${dto.TotalPrice:F2}").Bold().FontSize(11).FontColor(Colors.Blue.Darken2);
                    });
                });
            });

            // Payment details
            if (dto.PaymentDate.HasValue)
            {
                col.Item().PaddingTop(20).Background(Colors.Green.Lighten4).Padding(10).Row(row =>
                {
                    row.RelativeItem().Text("Payment Status").Bold();
                    row.RelativeItem().AlignRight().Column(c =>
                    {
                        c.Item().AlignRight().Text("PAID").Bold().FontColor(Colors.Green.Darken2);
                        c.Item().AlignRight().Text($"{dto.PaymentMethod}  ·  {dto.PaymentDate:dd MMM yyyy}").FontColor(Colors.Grey.Darken1);
                    });
                });
            }
        });
    }

    private void ComposeItemsTable(IContainer container)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(4);  // Product name
                cols.RelativeColumn(1);  // Qty
                cols.RelativeColumn(2);  // Unit price
                cols.RelativeColumn(2);  // Subtotal
            });

            // Header row
            table.Header(header =>
            {
                header.Cell().Background(Colors.Blue.Darken2).Padding(6).Text("Product").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Blue.Darken2).Padding(6).AlignCenter().Text("Qty").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Blue.Darken2).Padding(6).AlignRight().Text("Unit Price").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Blue.Darken2).Padding(6).AlignRight().Text("Subtotal").Bold().FontColor(Colors.White);
            });

            // Data rows
            foreach (var (item, index) in dto.Items.Select((x, i) => (x, i)))
            {
                var bg = index % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;

                table.Cell().Background(bg).Padding(6).Text(item.ProductName);
                table.Cell().Background(bg).Padding(6).AlignCenter().Text(item.Quantity.ToString());
                table.Cell().Background(bg).Padding(6).AlignRight().Text($"${item.UnitPrice:F2}");
                table.Cell().Background(bg).Padding(6).AlignRight().Text($"${item.SubTotal:F2}");
            }
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(6).Row(row =>
        {
            row.RelativeItem().Text("Thank you for choosing EFitness!").FontColor(Colors.Grey.Darken1).Italic();
            row.ConstantItem(100).AlignRight().Text(x =>
            {
                x.Span("Page ").FontColor(Colors.Grey.Darken1);
                x.CurrentPageNumber().FontColor(Colors.Grey.Darken1);
                x.Span(" of ").FontColor(Colors.Grey.Darken1);
                x.TotalPages().FontColor(Colors.Grey.Darken1);
            });
        });
    }
}
