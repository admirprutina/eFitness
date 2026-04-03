using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed class GetAverageRatingQueryHandler(IAppDbContext ctx) : IRequestHandler<GetAverageRatingQuery, GetAverageRatingDto>
    {
        public async Task<GetAverageRatingDto> Handle(GetAverageRatingQuery request, CancellationToken ct)
        {
            var query = ctx.Feedbacks.AsQueryable();

            if (request.TrainerId.HasValue)
                query = query.Where(f => f.TrainerId == request.TrainerId.Value);
            else if (request.ProductId.HasValue)
                query = query.Where(f => f.ProductId == request.ProductId.Value);

            var feedbacks = await query.ToListAsync(ct);

            var totalReviews = feedbacks.Count;
            var averageRating = totalReviews > 0
                ? Math.Round(feedbacks.Average(f => f.Rating), 2)
                : 0;

            return new GetAverageRatingDto(
                request.TrainerId,
                request.ProductId,
                averageRating,
                totalReviews);
        }
    }
}
