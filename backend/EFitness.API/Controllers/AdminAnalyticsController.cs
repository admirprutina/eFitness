using EFitness.Application.Modules.Analytics.Dtos;
using EFitness.Application.Modules.Analytics.GetDashboardOverview;
using EFitness.Application.Modules.Analytics.GetOrdersByStatus;
using EFitness.Application.Modules.Analytics.GetOrdersTrend;
using EFitness.Application.Modules.Analytics.GetSubscriptionsByPlan;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("[controller]")]
public class AdminAnalyticsController(ISender sender) : ControllerBase
{
    [HttpGet("overview")]
    public async Task<DashboardOverviewDto> GetOverview(CancellationToken ct) =>
        await sender.Send(new GetDashboardOverviewQuery(), ct);

    [HttpGet("orders-trend")]
    public async Task<List<RevenueByDayDto>> GetOrdersTrend(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct) =>
        await sender.Send(new GetOrdersTrendQuery(year, month), ct);

    [HttpGet("orders-by-status")]
    public async Task<List<OrdersByStatusDto>> GetOrdersByStatus(CancellationToken ct) =>
        await sender.Send(new GetOrdersByStatusQuery(), ct);

    [HttpGet("subscriptions-by-plan")]
    public async Task<List<SubscriptionsByPlanDto>> GetSubscriptionsByPlan(CancellationToken ct) =>
        await sender.Send(new GetSubscriptionsByPlanQuery(), ct);
}
