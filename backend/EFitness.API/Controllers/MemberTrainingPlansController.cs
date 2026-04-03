using EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.GetById;
using EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.List;


namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("member/training-plans")]
    [Authorize(Roles = "Member")]
    public class MemberTrainingPlansController : ControllerBase
    {
        private readonly ISender _sender;

        public MemberTrainingPlansController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<PageResult<ListMemberTrainingPlansQueryDto>> List(
            [FromQuery] ListMemberTrainingPlansQuery query,
            CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }

        [HttpGet("{id:int}")]
        public async Task<GetMemberTrainingPlanByIdQueryDto> GetById(
            int id,
            CancellationToken ct)
        {
            return await _sender.Send(new GetMemberTrainingPlanByIdQuery
            {
                Id = id
            }, ct);
        }
    }
}