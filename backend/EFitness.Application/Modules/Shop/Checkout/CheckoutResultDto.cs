namespace EFitness.Application.Modules.Shop.Checkout
{
    public sealed record CheckoutResultDto(int OrderId, decimal TotalPrice, int ItemCount);
}
