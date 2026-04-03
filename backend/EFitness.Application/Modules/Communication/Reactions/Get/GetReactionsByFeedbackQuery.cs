using MediatR;

namespace EFitness.Application.Modules.Communication.Reactions.Get
{
    public sealed record GetReactionsByFeedbackQuery(int FeedbackId) : IRequest<IEnumerable<GetReactionDto>>;
}
