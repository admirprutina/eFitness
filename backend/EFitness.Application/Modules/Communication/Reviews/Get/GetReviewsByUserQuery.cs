using MediatR;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed record GetReviewsByUserQuery(int UserId) : IRequest<IEnumerable<GetReviewDto>>;
}
