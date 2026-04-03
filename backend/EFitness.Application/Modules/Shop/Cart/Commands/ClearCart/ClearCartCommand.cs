using MediatR;

namespace EFitness.Application.Modules.Shop.Cart.Commands.ClearCart
{
    public sealed record ClearCartCommand(int MemberId) : IRequest<Unit>;
}
