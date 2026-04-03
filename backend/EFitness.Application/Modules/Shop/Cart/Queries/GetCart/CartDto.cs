namespace EFitness.Application.Modules.Shop.Cart.Queries.GetCart
{
    public sealed record CartDto(int MemberId, List<CartItemDto> Items, decimal TotalPrice);

    public sealed record CartItemDto(
        int CartItemId,
        int ProductId,
        string ProductName,
        decimal UnitPrice,
        int Quantity,
        decimal Subtotal,
        int AvailableStock,
        string? ImageUrl);
}
