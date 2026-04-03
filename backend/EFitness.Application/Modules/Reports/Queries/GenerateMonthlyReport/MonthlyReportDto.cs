namespace EFitness.Application.Modules.Reports.Queries.GenerateMonthlyReport;

public class MonthlyReportDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");

    public int TotalOrders { get; set; }
    public decimal TotalOrderRevenue { get; set; }

    public int TotalNewSubscriptions { get; set; }

    public List<ReportOrderRowDto> Orders { get; set; } = new();
    public List<ReportSubscriptionRowDto> Subscriptions { get; set; } = new();
}

public class ReportOrderRowDto
{
    public int OrderId { get; set; }
    public string MemberName { get; set; } = null!;
    public DateTime OrderedAt { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalPrice { get; set; }
}

public class ReportSubscriptionRowDto
{
    public string MemberName { get; set; } = null!;
    public string MembershipName { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = null!;
}
