namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Commands.Remove
{
    public sealed class RemoveMealPlanAssignmentCommand : IRequest
    {
        public int Id { get; set; }
    }
}
