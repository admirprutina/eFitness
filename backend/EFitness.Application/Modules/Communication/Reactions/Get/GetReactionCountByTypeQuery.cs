using MediatR;

namespace EFitness.Application.Modules.Communication.Reactions.Get
{
    public sealed record GetReactionCountByTypeQuery(int FeedbackId) : IRequest<Dictionary<string, int>>;
}
