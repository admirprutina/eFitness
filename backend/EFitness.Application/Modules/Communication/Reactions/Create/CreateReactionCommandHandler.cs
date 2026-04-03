using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reactions.Create
{
    public sealed class CreateReactionCommandHandler(IAppDbContext ctx) : IRequestHandler<CreateReactionCommand, CreateReactionCommandDto>
    {
        public async Task<CreateReactionCommandDto> Handle(CreateReactionCommand request, CancellationToken ct)
        {
            // Verify user exists
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.UserId == request.UserId, ct)
                ?? throw new NotFoundException("User not found.");

            // Verify feedback exists
            var feedback = await ctx.Feedbacks.FirstOrDefaultAsync(f => f.FeedbackId == request.FeedbackId, ct)
                ?? throw new NotFoundException("Feedback not found.");

            // Check if user already reacted to this feedback
            var existingReaction = await ctx.Reactions
                .FirstOrDefaultAsync(r => r.UserId == request.UserId && r.FeedbackId == request.FeedbackId, ct);

            if (existingReaction != null)
            {
                throw new ConflictException("User has already reacted to this feedback.");
            }

            var reaction = new ReactionEntity
            {
                UserId = request.UserId,
                FeedbackId = request.FeedbackId,
                ReactionType = request.ReactionType
            };

            ctx.Reactions.Add(reaction);
            await ctx.SaveChangesAsync(ct);

            return new CreateReactionCommandDto(
                reaction.ReactionId,
                reaction.UserId,
                reaction.FeedbackId,
                reaction.ReactionType,
                reaction.CreatedAtUtc);
        }
    }
}
