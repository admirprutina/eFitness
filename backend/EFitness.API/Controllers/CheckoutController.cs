using EFitness.Application.Modules.Shop.Checkout;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/checkout")]
[Authorize]
public sealed class CheckoutController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CheckoutResultDto>> Checkout(
        [FromBody] CheckoutCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return Ok(result);
    }
}
