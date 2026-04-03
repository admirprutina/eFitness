using MediatR;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed record GetReviewsByProductQuery(int ProductId) : IRequest<IEnumerable<GetProductReviewDto>>;
}
