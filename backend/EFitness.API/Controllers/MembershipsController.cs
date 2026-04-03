using EFitness.Application.Modules.Memberships.Memberships.Queries.ListMemberships;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/memberships")]
public sealed class MembershipsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ListMembershipsQueryDto>>> GetMemberships(CancellationToken ct)
    {
        var result = await mediator.Send(new ListMembershipsQuery(), ct);
        return Ok(result);
    }
}
