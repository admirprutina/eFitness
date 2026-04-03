using EFitness.Application.Modules.Reports.Queries.GenerateMonthlyReport;

namespace EFitness.Application.Common.Interfaces;

public interface IMonthlyReportGenerator
{
    byte[] Generate(MonthlyReportDto dto);
}
