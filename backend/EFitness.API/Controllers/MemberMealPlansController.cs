using EFitness.Application.Modules.Nutrition.MemberMealPlans.Queries.GetById;
using EFitness.Application.Modules.Nutrition.MemberMealPlans.Queries.List;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("member/meal-plans")]
    [Authorize(Roles = "Member")]
    public class MemberMealPlansController : ControllerBase
    {
        private readonly ISender _sender;

        public MemberMealPlansController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<PageResult<ListMemberMealPlansQueryDto>> List(
            [FromQuery] ListMemberMealPlansQuery query,
            CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }

        [HttpGet("{id:int}")]
        public async Task<GetMemberMealPlanByIdQueryDto> GetById(
            int id,
            CancellationToken ct)
        {
            return await _sender.Send(new GetMemberMealPlanByIdQuery { Id = id }, ct);
        }
    }
}
