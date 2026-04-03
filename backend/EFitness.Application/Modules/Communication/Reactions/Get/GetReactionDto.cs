namespace EFitness.Application.Modules.Communication.Reactions.Get
{
    public sealed record GetReactionDto(
        int ReactionId,
        int UserId,
        string UserName,
        int FeedbackId,
        string ReactionType,
        DateTime CreatedAtUtc);
}
