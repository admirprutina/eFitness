using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;

namespace EFitness.Application.Modules.Analytics.GetDashboardOverview;

public record GetDashboardOverviewQuery : IRequest<DashboardOverviewDto>;
