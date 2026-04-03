namespace EFitness.Application.Modules.Analytics.Dtos;

public class DashboardOverviewDto
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ActiveSubscriptions { get; set; }
    public int TotalMembers { get; set; }
    public int OrdersThisMonth { get; set; }
    public decimal RevenueThisMonth { get; set; }
}
