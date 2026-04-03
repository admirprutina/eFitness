using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;

namespace EFitness.Application.Modules.Analytics.GetOrdersByStatus;

public record GetOrdersByStatusQuery : IRequest<List<OrdersByStatusDto>>;
