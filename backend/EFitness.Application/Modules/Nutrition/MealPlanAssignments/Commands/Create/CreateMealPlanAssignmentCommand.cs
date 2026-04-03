namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Commands.Create
{
    public sealed class CreateMealPlanAssignmentCommand : IRequest<int>
    {
        public int MemberId { get; set; }
        public int MealPlanId { get; set; }
        public string? Notes { get; set; }
    }
}
