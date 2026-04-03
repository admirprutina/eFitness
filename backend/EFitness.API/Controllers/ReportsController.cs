using EFitness.Application.Modules.Reports.Queries.GenerateMonthlyReport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("[controller]")]
public class ReportsController(ISender sender) : ControllerBase
{
    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthlyReport(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct)
    {
        var bytes = await sender.Send(new GenerateMonthlyReportQuery(year, month), ct);

        return File(bytes, "application/pdf", $"report-{year}-{month:D2}.pdf");
    }
}
