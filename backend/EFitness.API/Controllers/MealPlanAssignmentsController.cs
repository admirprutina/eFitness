using EFitness.Application.Modules.Nutrition.MealPlanAssignments.Commands.Create;
using EFitness.Application.Modules.Nutrition.MealPlanAssignments.Commands.Remove;
using EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMealPlanAssignments;
using EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMealPlansForAssignment;
using EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMembersForAssignment;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MealPlanAssignmentsController : ControllerBase
    {
        private readonly ISender _sender;

        public MealPlanAssignmentsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        [Authorize(Roles = "Trainer")]
        public async Task<PageResult<ListMealPlanAssignmentsQueryDto>> List(
            [FromQuery] ListMealPlanAssignmentsQuery query,
            CancellationToken ct)
        {
            return await _sender.Send(query, ct);
        }

        [HttpGet("meal-plans")]
        [Authorize(Roles = "Trainer")]
        public async Task<IReadOnlyList<ListMealPlansForAssignmentQueryDto>> ListMealPlans(
            CancellationToken ct)
        {
            return await _sender.Send(new ListMealPlansForAssignmentQuery(), ct);
        }

        [HttpGet("members")]
        [Authorize(Roles = "Trainer")]
        public async Task<IReadOnlyList<ListMembersForAssignmentQueryDto>> ListMembers(
            CancellationToken ct)
        {
            return await _sender.Send(new ListMembersForAssignmentQuery(), ct);
        }

        [HttpPost]
        [Authorize(Roles = "Trainer")]
        public async Task<ActionResult<int>> Create(CreateMealPlanAssignmentCommand command, CancellationToken ct)
        {
            int id = await _sender.Send(command, ct);

            return Ok(new { id });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _sender.Send(new RemoveMealPlanAssignmentCommand { Id = id }, ct);

            return NoContent();
        }
    }
}
