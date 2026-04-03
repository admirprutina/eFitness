namespace EFitness.Application.Modules.Communication.Reactions.Update
{
    public sealed record UpdateReactionCommandDto(
        int ReactionId,
        int UserId,
        int FeedbackId,
        string ReactionType,
        DateTime ModifiedAtUtc);
}
