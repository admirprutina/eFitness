namespace EFitness.Application.Modules.Shop.Orders.Queries.GenerateInvoice;

public class GenerateInvoiceDto
{
    public int OrderId { get; set; }
    public DateTime OrderedAt { get; set; }
    public string MemberFullName { get; set; } = null!;
    public string MemberEmail { get; set; } = null!;
    public List<InvoiceLineItemDto> Items { get; set; } = new();
    public decimal TotalPrice { get; set; }
    public string PaymentMethod { get; set; } = "N/A";
    public DateTime? PaymentDate { get; set; }
}

public class InvoiceLineItemDto
{
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal => Quantity * UnitPrice;
}
