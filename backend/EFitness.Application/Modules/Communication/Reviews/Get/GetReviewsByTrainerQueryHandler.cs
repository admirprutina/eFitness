using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed class GetReviewsByTrainerQueryHandler(IAppDbContext ctx) : IRequestHandler<GetReviewsByTrainerQuery, IEnumerable<GetReviewDto>>
    {
        public async Task<IEnumerable<GetReviewDto>> Handle(GetReviewsByTrainerQuery request, CancellationToken ct)
        {
            // Query Feedbacks instead of Reviews, filtering by TrainerId
            var reviews = await ctx.Feedbacks
                .Where(f => f.TrainerId == request.TrainerId) // Filter by trainer
                .Include(f => f.User)
                .Include(f => f.Trainer)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new GetReviewDto(
                    f.FeedbackId, // Map FeedbackId to ReviewId
                    f.UserId,
                    $"{f.User.FirstName} {f.User.LastName}",
                    f.TrainerId!.Value, // Safe because we filtered by TrainerId
                    $"{f.Trainer!.User.FirstName} {f.Trainer.User.LastName}",
                    f.Rating,
                    f.Comment,
                    f.CreatedAt))
                .ToListAsync(ct);

            return reviews;
        }
    }
}
