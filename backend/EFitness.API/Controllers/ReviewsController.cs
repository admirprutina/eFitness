using EFitness.Application.Modules.Communication.Reviews.Create;
using EFitness.Application.Modules.Communication.Reviews.Get;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/reviews")]
[Authorize]
public sealed class ReviewsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateReviewCommandDto>> CreateReview(
        [FromBody] CreateReviewCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(CreateReview), new { reviewId = result.ReviewId }, result);
    }

    [HttpGet("trainer/{trainerId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GetReviewDto>>> GetReviewsByTrainer(
        int trainerId,
        CancellationToken ct)
    {
        var query = new GetReviewsByTrainerQuery(trainerId);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("user/{userId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GetReviewDto>>> GetReviewsByUser(
        int userId,
        CancellationToken ct)
    {
        var query = new GetReviewsByUserQuery(userId);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }
    [HttpGet("product/{productId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GetProductReviewDto>>> GetReviewsByProduct(
        int productId,
        CancellationToken ct)
    {
        var query = new GetReviewsByProductQuery(productId);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("trainer/{trainerId}/average-rating")]
    [AllowAnonymous]
    public async Task<ActionResult<GetAverageRatingDto>> GetAverageRatingByTrainer(
        int trainerId,
        CancellationToken ct)
    {
        var query = new GetAverageRatingQuery(TrainerId: trainerId);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    [HttpGet("product/{productId}/average-rating")]
    [AllowAnonymous]
    public async Task<ActionResult<GetAverageRatingDto>> GetAverageRatingByProduct(
        int productId,
        CancellationToken ct)
    {
        var query = new GetAverageRatingQuery(ProductId: productId);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }
}
