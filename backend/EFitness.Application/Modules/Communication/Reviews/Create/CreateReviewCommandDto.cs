namespace EFitness.Application.Modules.Communication.Reviews.Create
{
    public sealed record CreateReviewCommandDto(
        int ReviewId,
        int UserId,
        int TrainerId,
        int Rating,
        string? Comment,
        DateTime CreatedAtUtc);
}
