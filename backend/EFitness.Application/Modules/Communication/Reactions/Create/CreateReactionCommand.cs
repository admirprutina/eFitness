using MediatR;

namespace EFitness.Application.Modules.Communication.Reactions.Create
{
    public sealed record CreateReactionCommand(
        int UserId,
        int FeedbackId,
        string ReactionType) : IRequest<CreateReactionCommandDto>;
}
