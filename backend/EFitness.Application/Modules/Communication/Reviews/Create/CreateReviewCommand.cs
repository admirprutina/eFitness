using MediatR;

namespace EFitness.Application.Modules.Communication.Reviews.Create
{
    public sealed record CreateReviewCommand(
        int UserId,
        int TrainerId,
        int Rating,
        string? Comment) : IRequest<CreateReviewCommandDto>;
}
