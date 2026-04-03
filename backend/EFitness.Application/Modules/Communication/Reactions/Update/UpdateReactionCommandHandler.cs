using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reactions.Update
{
    public sealed class UpdateReactionCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdateReactionCommand, UpdateReactionCommandDto>
    {
        public async Task<UpdateReactionCommandDto> Handle(UpdateReactionCommand request, CancellationToken ct)
        {
            var reaction = await ctx.Reactions.FirstOrDefaultAsync(r => r.ReactionId == request.ReactionId, ct)
                ?? throw new NotFoundException("Reaction not found.");

            reaction.ReactionType = request.ReactionType;

            await ctx.SaveChangesAsync(ct);

            return new UpdateReactionCommandDto(
                reaction.ReactionId,
                reaction.UserId,
                reaction.FeedbackId,
                reaction.ReactionType,
                reaction.ModifiedAtUtc ?? reaction.CreatedAtUtc);
        }
    }
}
