using MediatR;

namespace EFitness.Application.Modules.Shop.Cart.Commands.RemoveFromCart
{
    public sealed record RemoveFromCartCommand(int MemberId, int ProductId) : IRequest<Unit>;
}
