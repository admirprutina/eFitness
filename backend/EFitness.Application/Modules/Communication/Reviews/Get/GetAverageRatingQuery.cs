using MediatR;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed record GetAverageRatingQuery(int? TrainerId = null, int? ProductId = null) : IRequest<GetAverageRatingDto>;
}
