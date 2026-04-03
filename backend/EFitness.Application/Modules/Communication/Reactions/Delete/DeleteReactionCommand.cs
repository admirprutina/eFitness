using MediatR;

namespace EFitness.Application.Modules.Communication.Reactions.Delete
{
    public sealed record DeleteReactionCommand(int ReactionId) : IRequest<Unit>;
}
