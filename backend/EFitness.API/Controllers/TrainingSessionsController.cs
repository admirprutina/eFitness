using EFitness.Application.Modules.Training.Sessions.Queries.List;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public sealed class TrainingSessionsController : ControllerBase
    {
        private readonly ISender _sender;

        public TrainingSessionsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        [Authorize(Roles = "Trainer")]
        public async Task<IReadOnlyList<ListTrainingSessionsQueryDto>> List(CancellationToken ct = default)
        {
            return await _sender.Send(new ListTrainingSessionsQuery(), ct);
        }
    }
}