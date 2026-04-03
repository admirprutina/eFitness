using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reactions.Get
{
    public sealed class GetReactionCountByTypeQueryHandler(IAppDbContext ctx) : IRequestHandler<GetReactionCountByTypeQuery, Dictionary<string, int>>
    {
        public async Task<Dictionary<string, int>> Handle(GetReactionCountByTypeQuery request, CancellationToken ct)
        {
            var reactionCounts = await ctx.Reactions
                .Where(r => r.FeedbackId == request.FeedbackId)
                .GroupBy(r => r.ReactionType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Type, x => x.Count, ct);

            return reactionCounts;
        }
    }
}
