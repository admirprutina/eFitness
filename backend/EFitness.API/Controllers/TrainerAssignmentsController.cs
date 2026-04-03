using EFitness.Application.Modules.Training.TrainerAssignments.Commands.Create;
using EFitness.Application.Modules.Training.TrainerAssignments.Commands.Remove;
using EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetTrainerMembers;
using EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListAvailableMembersForAssignment;
using EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListTrainers;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TrainerAssignmentsController : ControllerBase
    {
        private readonly ISender _sender;

        public TrainerAssignmentsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<int>> Create(CreateTrainerAssignmentCommand command, CancellationToken ct)
        {
            int id = await _sender.Send(command, ct);

            return Ok(new { id });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _sender.Send(new RemoveTrainerAssignmentCommand { Id = id }, ct);

            return NoContent();
        }

        [HttpGet("trainers")]
        [Authorize(Roles = "Admin")]
        public async Task<PageResult<ListTrainersForAssignmentsQueryDto>> ListTrainers(
            [FromQuery] ListTrainersForAssignmentsQuery query,
            CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }

        [HttpGet("trainer/{trainerId:int}/members")]
        [Authorize(Roles = "Admin")]
        public async Task<IReadOnlyList<GetTrainerMembersQueryDto>> GetTrainerMembers(
            int trainerId,
            CancellationToken ct)
        {
            return await _sender.Send(new GetTrainerMembersQuery
            {
                TrainerId = trainerId
            }, ct);
        }

        [HttpGet("available-members")]
        [Authorize(Roles = "Admin")]
        public async Task<IReadOnlyList<ListAvailableMembersForAssignmentQueryDto>> ListAvailableMembers(
            CancellationToken ct)
        {
            return await _sender.Send(new ListAvailableMembersForAssignmentQuery(), ct);
        }
    }
}