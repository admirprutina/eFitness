namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed record GetProductReviewDto(
        int ReviewId,
        int UserId,
        string UserName,
        int ProductId,
        string ProductName,
        int Rating,
        string? Comment,
        DateTime CreatedAtUtc);
}
