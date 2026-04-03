using EFitness.Application.Modules.Training.Plans.Commands.Create;
using EFitness.Application.Modules.Training.Plans.Commands.Delete;
using EFitness.Application.Modules.Training.Plans.Commands.Update;
using EFitness.Application.Modules.Training.Plans.Queries.GetById;
using EFitness.Application.Modules.Training.Plans.Queries.List;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TrainingPlansController : ControllerBase
    {
        private readonly ISender _sender;

        public TrainingPlansController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        [Authorize(Roles = "Trainer")]
        public async Task<ActionResult<int>> Create(CreateTrainingPlanCommand command, CancellationToken ct)
        {
            int id = await _sender.Send(command, ct);

            return Ok(new { id });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> Update(int id, UpdateTrainingPlanCommand command, CancellationToken ct)
        {
            command.Id = id;

            await _sender.Send(command, ct);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _sender.Send(new DeleteTrainingPlanCommand { Id = id }, ct);

            return NoContent();
        }

        [HttpGet]
        [Authorize(Roles = "Trainer")]
        public async Task<PageResult<ListTrainingPlansQueryDto>> List([FromQuery] ListTrainingPlansQuery query, CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Trainer")]
        public async Task<GetTrainingPlanByIdQueryDto> GetById(int id, CancellationToken ct)
        {
            return await _sender.Send(new GetTrainingPlanByIdQuery { Id = id }, ct);
        }
    }
}