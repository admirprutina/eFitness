namespace EFitness.Application.Modules.Communication.Reactions.Create
{
    public sealed record CreateReactionCommandDto(
        int ReactionId,
        int UserId,
        int FeedbackId,
        string ReactionType,
        DateTime CreatedAtUtc);
}
