using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reactions.Delete
{
    public sealed class DeleteReactionCommandHandler(IAppDbContext ctx) : IRequestHandler<DeleteReactionCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteReactionCommand request, CancellationToken ct)
        {
            var reaction = await ctx.Reactions.FirstOrDefaultAsync(r => r.ReactionId == request.ReactionId, ct)
                ?? throw new NotFoundException("Reaction not found.");

            ctx.Reactions.Remove(reaction);
            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
