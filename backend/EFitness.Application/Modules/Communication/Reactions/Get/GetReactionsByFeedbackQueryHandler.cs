using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reactions.Get
{
    public sealed class GetReactionsByFeedbackQueryHandler(IAppDbContext ctx) : IRequestHandler<GetReactionsByFeedbackQuery, IEnumerable<GetReactionDto>>
    {
        public async Task<IEnumerable<GetReactionDto>> Handle(GetReactionsByFeedbackQuery request, CancellationToken ct)
        {
            var reactions = await ctx.Reactions
                .Where(r => r.FeedbackId == request.FeedbackId)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAtUtc)
                .Select(r => new GetReactionDto(
                    r.ReactionId,
                    r.UserId,
                    $"{r.User.FirstName} {r.User.LastName}",
                    r.FeedbackId,
                    r.ReactionType,
                    r.CreatedAtUtc))
                .ToListAsync(ct);

            return reactions;
        }
    }
}
