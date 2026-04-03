using MediatR;

namespace EFitness.Application.Modules.Shop.Cart.Queries.GetCart
{
    public sealed record GetCartQuery(int MemberId) : IRequest<CartDto>;
}
