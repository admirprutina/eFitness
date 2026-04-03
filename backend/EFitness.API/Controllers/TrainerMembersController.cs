using EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetMyTrainerMemberDetails;
using EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetMyTrainerMembers;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TrainerMembersController : ControllerBase
    {
        private readonly ISender _sender;

        public TrainerMembersController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        [Authorize(Roles = "Trainer")]
        public async Task<PageResult<GetMyTrainerMembersQueryDto>> GetMyMembers(
            [FromQuery] GetMyTrainerMembersQuery query,
            CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }

        [HttpGet("{memberId:int}")]
        [Authorize(Roles = "Trainer")]
        public async Task<GetMyTrainerMemberDetailsQueryDto> GetMyMemberDetails(int memberId, CancellationToken ct)
        {
            return await _sender.Send(new GetMyTrainerMemberDetailsQuery
            {
                MemberId = memberId
            }, ct);
        }
    }
}