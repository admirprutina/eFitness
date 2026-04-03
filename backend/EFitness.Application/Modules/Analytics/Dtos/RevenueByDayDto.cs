namespace EFitness.Application.Modules.Analytics.Dtos;

public class RevenueByDayDto
{
    public string Date { get; set; } = null!;
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}
