using MediatR;

namespace EFitness.Application.Modules.Shop.Cart.Commands.UpdateCartItem
{
    public sealed record UpdateCartItemCommand(int MemberId, int ProductId, int Quantity) : IRequest<Unit>;
}
