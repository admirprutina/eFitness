using MediatR;

namespace EFitness.Application.Modules.Communication.Reactions.Update
{
    public sealed record UpdateReactionCommand(
        int ReactionId,
        string ReactionType) : IRequest<UpdateReactionCommandDto>;
}
