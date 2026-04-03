using EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateReply;
using EFitness.Application.Modules.Communication.SupportRequests.Commands.CreateRequest;
using EFitness.Application.Modules.Communication.SupportRequests.Commands.Update;
using EFitness.Application.Modules.Communication.SupportRequests.Queries.GetAllSupportRequests;
using EFitness.Application.Modules.Communication.SupportRequests.Queries.GetById;
using EFitness.Application.Modules.Communication.SupportRequests.Queries.GetMySupportRequests;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SupportRequestsController : ControllerBase
    {
        private readonly ISender _sender;

        public SupportRequestsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        [Authorize(Roles = "Member,Trainer")]
        public async Task<ActionResult<int>> Create(CreateSupportRequestCommand command, CancellationToken ct)
        {
            int id = await _sender.Send(command, ct);

            return Ok(new { id });
        }

        [HttpPost("{supportRequestId:int}/replies")]
        [Authorize(Roles = "Member,Trainer,Admin")]
        public async Task<ActionResult<int>> CreateReply(int supportRequestId, CreateSupportReplyCommand command, CancellationToken ct)
        {
            command.SupportRequestId = supportRequestId;

            int id = await _sender.Send(command, ct);

            return Ok(new { id });
        }

        [HttpPut("{supportRequestId:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int supportRequestId, UpdateSupportRequestStatusCommand command, CancellationToken ct)
        {
            command.SupportRequestId = supportRequestId;

            await _sender.Send(command, ct);

            return NoContent();
        }

        [HttpGet("my")]
        [Authorize(Roles = "Member,Trainer")]
        public async Task<PageResult<GetMySupportRequestsQueryDto>> GetMy([FromQuery] GetMySupportRequestsQuery query, CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Member,Trainer,Admin")]
        public async Task<GetSupportRequestByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            return await _sender.Send(new GetSupportRequestByIdQuery { Id = id }, ct);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<PageResult<GetAllSupportRequestsQueryDto>> GetAll([FromQuery] GetAllSupportRequestsQuery query, CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }
    }
}