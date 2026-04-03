namespace EFitness.Application.Modules.Communication.Reviews.Get
{
    public sealed record GetAverageRatingDto(
        int? TrainerId,
        int? ProductId,
        double AverageRating,
        int TotalReviews);
}
