using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;

namespace EFitness.Application.Modules.Analytics.GetOrdersTrend;

public record GetOrdersTrendQuery(int Year, int Month) : IRequest<List<RevenueByDayDto>>;
