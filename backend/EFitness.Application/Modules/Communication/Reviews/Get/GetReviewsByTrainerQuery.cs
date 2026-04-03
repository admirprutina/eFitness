using MediatR;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed record GetReviewsByTrainerQuery(int TrainerId) : IRequest<IEnumerable<GetReviewDto>>;
}
