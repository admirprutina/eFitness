using EFitness.Application.Modules.Analytics.Dtos;
using MediatR;

namespace EFitness.Application.Modules.Analytics.GetSubscriptionsByPlan;

public record GetSubscriptionsByPlanQuery : IRequest<List<SubscriptionsByPlanDto>>;
