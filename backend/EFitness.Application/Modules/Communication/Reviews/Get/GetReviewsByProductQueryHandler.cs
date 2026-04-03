using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed class GetReviewsByProductQueryHandler(IAppDbContext ctx) : IRequestHandler<GetReviewsByProductQuery, IEnumerable<GetProductReviewDto>>
    {
        public async Task<IEnumerable<GetProductReviewDto>> Handle(GetReviewsByProductQuery request, CancellationToken ct)
        {
            var reviews = await ctx.Feedbacks
                .Where(f => f.ProductId == request.ProductId)
                .Include(f => f.User)
                .Include(f => f.Product)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new GetProductReviewDto(
                    f.FeedbackId,
                    f.UserId,
                    $"{f.User.FirstName} {f.User.LastName}",
                    f.ProductId!.Value,
                    f.Product!.Name,
                    f.Rating,
                    f.Comment,
                    f.CreatedAt))
                .ToListAsync(ct);

            return reviews;
        }
    }
}
