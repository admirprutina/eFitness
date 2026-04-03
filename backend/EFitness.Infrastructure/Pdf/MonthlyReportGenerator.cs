using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Reports.Queries.GenerateMonthlyReport;
using EFitness.Infrastructure.Pdf.Templates;
using QuestPDF.Fluent;

namespace EFitness.Infrastructure.Pdf;

public class MonthlyReportGenerator : IMonthlyReportGenerator
{
    public byte[] Generate(MonthlyReportDto dto)
    {
        var document = new MonthlyReportDocument(dto);
        return document.GeneratePdf();
    }
}
