using MediatR;

namespace EFitness.Application.Modules.Shop.Cart.Commands.AddToCart
{
    public sealed record AddToCartCommand(int MemberId, int ProductId, int Quantity) : IRequest<Unit>;
}
