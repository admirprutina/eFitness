using EFitness.Application.Modules.Reports.Queries.GenerateMonthlyReport;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EFitness.Infrastructure.Pdf.Templates;

public class MonthlyReportDocument(MonthlyReportDto dto) : IDocument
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

            row.ConstantItem(200).Column(col =>
            {
                col.Item().AlignRight().Text("MONTHLY REPORT").Bold().FontSize(16).FontColor(Colors.Grey.Darken3);
                col.Item().AlignRight().Text(dto.MonthName).FontSize(12).FontColor(Colors.Blue.Darken2);
                col.Item().AlignRight().Text($"Generated: {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC").FontSize(9).FontColor(Colors.Grey.Darken1);
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.PaddingTop(20).Column(col =>
        {
            // Summary cards
            col.Item().Row(row =>
            {
                row.RelativeItem().Padding(4).Background(Colors.Blue.Lighten4).Padding(12).Column(c =>
                {
                    c.Item().Text("Total Orders").Bold().FontColor(Colors.Blue.Darken3);
                    c.Item().PaddingTop(4).Text(dto.TotalOrders.ToString()).Bold().FontSize(20).FontColor(Colors.Blue.Darken2);
                });

                row.ConstantItem(8);

                row.RelativeItem().Padding(4).Background(Colors.Green.Lighten4).Padding(12).Column(c =>
                {
                    c.Item().Text("Order Revenue").Bold().FontColor(Colors.Green.Darken3);
                    c.Item().PaddingTop(4).Text($"${dto.TotalOrderRevenue:F2}").Bold().FontSize(20).FontColor(Colors.Green.Darken2);
                });

                row.ConstantItem(8);

                row.RelativeItem().Padding(4).Background(Colors.Orange.Lighten4).Padding(12).Column(c =>
                {
                    c.Item().Text("New Subscriptions").Bold().FontColor(Colors.Orange.Darken3);
                    c.Item().PaddingTop(4).Text(dto.TotalNewSubscriptions.ToString()).Bold().FontSize(20).FontColor(Colors.Orange.Darken2);
                });
            });

            // Orders section
            col.Item().PaddingTop(24).Text("Orders").Bold().FontSize(13);
            col.Item().PaddingTop(6).Element(ComposeOrdersTable);

            // Subscriptions section
            col.Item().PaddingTop(24).Text("New Subscriptions").Bold().FontSize(13);
            col.Item().PaddingTop(6).Element(ComposeSubscriptionsTable);
        });
    }

    private void ComposeOrdersTable(IContainer container)
    {
        if (!dto.Orders.Any())
        {
            container.Text("No orders for this period.").Italic().FontColor(Colors.Grey.Darken1);
            return;
        }

        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.ConstantColumn(60);   // Order ID
                cols.RelativeColumn(3);    // Member
                cols.RelativeColumn(2);    // Date
                cols.RelativeColumn(2);    // Status
                cols.RelativeColumn(2);    // Total
            });

            table.Header(header =>
            {
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Order #").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Member").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Date").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Status").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).AlignRight().Text("Total").Bold().FontColor(Colors.White);
            });

            foreach (var (order, index) in dto.Orders.Select((x, i) => (x, i)))
            {
                var bg = index % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;

                table.Cell().Background(bg).Padding(5).Text($"#{order.OrderId:D5}");
                table.Cell().Background(bg).Padding(5).Text(order.MemberName);
                table.Cell().Background(bg).Padding(5).Text(order.OrderedAt.ToString("dd MMM yyyy"));
                table.Cell().Background(bg).Padding(5).Text(order.Status);
                table.Cell().Background(bg).Padding(5).AlignRight().Text($"${order.TotalPrice:F2}");
            }
        });
    }

    private void ComposeSubscriptionsTable(IContainer container)
    {
        if (!dto.Subscriptions.Any())
        {
            container.Text("No new subscriptions for this period.").Italic().FontColor(Colors.Grey.Darken1);
            return;
        }

        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(3);   // Member
                cols.RelativeColumn(2);   // Plan
                cols.RelativeColumn(2);   // Start
                cols.RelativeColumn(2);   // End
                cols.RelativeColumn(1);   // Status
            });

            table.Header(header =>
            {
                header.Cell().Background(Colors.Orange.Darken2).Padding(5).Text("Member").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Orange.Darken2).Padding(5).Text("Plan").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Orange.Darken2).Padding(5).Text("Start").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Orange.Darken2).Padding(5).Text("End").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Orange.Darken2).Padding(5).Text("Status").Bold().FontColor(Colors.White);
            });

            foreach (var (sub, index) in dto.Subscriptions.Select((x, i) => (x, i)))
            {
                var bg = index % 2 == 0 ? Colors.White : Colors.Grey.Lighten4;

                table.Cell().Background(bg).Padding(5).Text(sub.MemberName);
                table.Cell().Background(bg).Padding(5).Text(sub.MembershipName);
                table.Cell().Background(bg).Padding(5).Text(sub.StartDate.ToString("dd MMM yyyy"));
                table.Cell().Background(bg).Padding(5).Text(sub.EndDate.ToString("dd MMM yyyy"));
                table.Cell().Background(bg).Padding(5).Text(sub.Status);
            }
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(6).Row(row =>
        {
            row.RelativeItem().Text("EFitness — Confidential Admin Report").FontColor(Colors.Grey.Darken1).Italic();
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
