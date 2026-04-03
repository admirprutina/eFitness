using EFitness.Application.Common; 
using EFitness.Application.Modules.Role.Members.Commands.Create;
using EFitness.Application.Modules.Role.Members.Commands.Delete;
using EFitness.Application.Modules.Role.Members.Commands.Update;
using EFitness.Application.Modules.Role.Members.Queries.GetById;
using EFitness.Application.Modules.Role.Members.Queries.List;
using EFitness.Application.Modules.Role.Members.Queries.Lookup;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly ISender _sender;
        public MembersController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("{id:int}")]
        public async Task<GetMemberByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            var memberDto = await _sender.Send(new GetMemberByIdQuery { Id = id }, ct);

            return memberDto;
        }

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateMemberCommand command, CancellationToken ct)
        {
            int id = await _sender.Send(command, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id:int}")]
        public async Task Update(int id, UpdateMemberCommand command, CancellationToken ct)
        {
            command.Id = id;

            await _sender.Send(command, ct);
        }

        [HttpDelete("{id:int}")]
        public async Task Delete(int id, CancellationToken ct)
        {
            await _sender.Send(new DeleteMemberCommand { Id = id }, ct);
        }

        [HttpGet]
        public async Task<PageResult<ListMembersQueryDto>> List(
            [FromQuery] ListMembersQuery query, CancellationToken ct)
        {
           var result = await _sender.Send(query, ct);
            return result;
        }

        [HttpGet("lookup")]
        [Authorize(Roles = "Trainer")]
        public async Task<IReadOnlyList<ListMemberLookupQueryDto>> Lookup(CancellationToken ct)
        {
            return await _sender.Send(new ListMemberLookupQuery(), ct);
        }
    }
}
