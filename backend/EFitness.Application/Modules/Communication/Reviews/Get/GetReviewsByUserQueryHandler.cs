using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed class GetReviewsByUserQueryHandler(IAppDbContext ctx) : IRequestHandler<GetReviewsByUserQuery, IEnumerable<GetReviewDto>>
    {
        public async Task<IEnumerable<GetReviewDto>> Handle(GetReviewsByUserQuery request, CancellationToken ct)
        {
            // Query Feedbacks instead of Reviews, filtering by UserId and TrainerId (not ProductId)
            var reviews = await ctx.Feedbacks
                .Where(f => f.UserId == request.UserId && f.TrainerId != null) // Only trainer reviews
                .Include(f => f.User)
                .Include(f => f.Trainer)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new GetReviewDto(
                    f.FeedbackId, // Map FeedbackId to ReviewId
                    f.UserId,
                    $"{f.User.FirstName} {f.User.LastName}",
                    f.TrainerId!.Value, // Safe because we filtered by TrainerId != null
                    $"{f.Trainer!.User.FirstName} {f.Trainer.User.LastName}",
                    f.Rating,
                    f.Comment,
                    f.CreatedAt))
                .ToListAsync(ct);

            return reviews;
        }
    }
}
