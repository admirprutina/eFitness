namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed record GetReviewDto(
        int ReviewId,
        int UserId,
        string UserName,
        int TrainerId,
        string TrainerName,
        int Rating,
        string? Comment,
        DateTime CreatedAtUtc);
}
