namespace EFitness.Application.Modules.Analytics.Dtos;

public class SubscriptionsByPlanDto
{
    public string PlanName { get; set; } = null!;
    public int Count { get; set; }
}
