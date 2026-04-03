using EFitness.Application.Modules.Communication.Reactions.Create;
using EFitness.Application.Modules.Communication.Reactions.Delete;
using EFitness.Application.Modules.Communication.Reactions.Get;
using EFitness.Application.Modules.Communication.Reactions.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/reactions")]
[Authorize]
public sealed class ReactionsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Create a new reaction to a feedback
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreateReactionCommandDto>> CreateReaction(
        [FromBody] CreateReactionCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetReactionsByFeedback), new { feedbackId = result.FeedbackId }, result);
    }

    /// <summary>
    /// Get all reactions for a specific feedback
    /// </summary>
    [HttpGet("feedback/{feedbackId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GetReactionDto>>> GetReactionsByFeedback(
        int feedbackId,
        CancellationToken ct)
    {
        var query = new GetReactionsByFeedbackQuery(feedbackId);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Get reaction count by type for a specific feedback
    /// </summary>
    [HttpGet("feedback/{feedbackId}/count-by-type")]
    [AllowAnonymous]
    public async Task<ActionResult<Dictionary<string, int>>> GetReactionCountByType(
        int feedbackId,
        CancellationToken ct)
    {
        var query = new GetReactionCountByTypeQuery(feedbackId);
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Update a reaction type
    /// </summary>
    [HttpPut("{reactionId}")]
    public async Task<ActionResult<UpdateReactionCommandDto>> UpdateReaction(
        int reactionId,
        [FromBody] UpdateReactionCommand command,
        CancellationToken ct)
    {
        var updateCommand = command with { ReactionId = reactionId };
        var result = await mediator.Send(updateCommand, ct);
        return Ok(result);
    }

    /// <summary>
    /// Delete a reaction
    /// </summary>
    [HttpDelete("{reactionId}")]
    public async Task<IActionResult> DeleteReaction(
        int reactionId,
        CancellationToken ct)
    {
        var command = new DeleteReactionCommand(reactionId);
        await mediator.Send(command, ct);
        return NoContent();
    }
}
