using MediatR;

namespace EFitness.Application.Modules.Shop.Checkout
{
    public sealed record CheckoutCommand(int MemberId, string PaymentMethod, string? Notes) : IRequest<CheckoutResultDto>;
}
