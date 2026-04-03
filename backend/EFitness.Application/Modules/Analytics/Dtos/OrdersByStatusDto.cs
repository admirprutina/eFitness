namespace EFitness.Application.Modules.Analytics.Dtos;

public class OrdersByStatusDto
{
    public string Status { get; set; } = null!;
    public int Count { get; set; }
}
