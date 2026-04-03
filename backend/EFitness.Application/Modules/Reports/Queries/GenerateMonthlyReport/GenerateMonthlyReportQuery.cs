using MediatR;

namespace EFitness.Application.Modules.Reports.Queries.GenerateMonthlyReport;

public record GenerateMonthlyReportQuery(int Year, int Month) : IRequest<byte[]>;
