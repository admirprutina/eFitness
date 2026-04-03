using EFitness.Application.Modules.Memberships.Subscriptions.Commands.CancelSubscription;
using EFitness.Application.Modules.Memberships.Subscriptions.Commands.UpdateExpiredSubscriptions;
using EFitness.Application.Modules.Memberships.Subscriptions.Create;
using EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetActivities;
using EFitness.Application.Modules.Memberships.Subscriptions.Queries.GetByMember;
using EFitness.Application.Modules.Memberships.Subscriptions.Update;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/subscriptions")]
[Authorize]
public sealed class SubscriptionsController(IMediator mediator) : ControllerBase
{
    [HttpGet("member/{memberId}")]
    public async Task<ActionResult<GetSubscriptionByMemberQueryDto?>> GetSubscriptionByMember(
        int memberId,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetSubscriptionByMemberQuery(memberId), ct);
        return Ok(result); // Returns null if no subscription found, which is valid
    }

    [HttpPost]
    public async Task<ActionResult<CreateSubscriptionCommandDto>> CreateSubscription(
        [FromBody] CreateSubscriptionCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(CreateSubscription), new { subscriptionId = result.SubscriptionId }, result);
    }

    [HttpPut("{subscriptionId}")]
    public async Task<ActionResult<UpdateSubscriptionCommandDto>> UpdateSubscription(
        int subscriptionId,
        [FromBody] UpdateSubscriptionCommand command,
        CancellationToken ct)
    {
        var updateCommand = command with { SubscriptionId = subscriptionId };
        var result = await mediator.Send(updateCommand, ct);
        return Ok(result);
    }

    [HttpDelete("{subscriptionId}")]
    public async Task<ActionResult<CancelSubscriptionCommandDto>> CancelSubscription(
        int subscriptionId,
        CancellationToken ct)
    {
        var result = await mediator.Send(new CancelSubscriptionCommand(subscriptionId), ct);
        return Ok(result);
    }

    [HttpPost("update-expired")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UpdateExpiredSubscriptionsCommandDto>> UpdateExpiredSubscriptions(
        CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateExpiredSubscriptionsCommand(), ct);
        return Ok(result);
    }

    [HttpGet("activities")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<SubscriptionActivityDto>>> GetActivities(
        [FromQuery] int? memberId,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetSubscriptionActivitiesQuery(memberId), ct);
        return Ok(result);
    }
}
