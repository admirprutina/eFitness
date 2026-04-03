namespace EFitness.Application.Modules.Nutrition.MemberMealPlans.Queries.GetById
{
    public sealed class GetMemberMealPlanByIdQueryDto
    {
        public int AssignmentId { get; init; }
        public int MealPlanId { get; init; }
        public string Name { get; init; } = null!;
        public string Description { get; init; } = null!;
        public int DurationDays { get; init; }
        public DateTime AssignedAt { get; init; }
        public string Status { get; init; } = null!;
        public string? Notes { get; init; }
        public List<MealItemDto> Meals { get; init; } = [];
    }

    public sealed class MealItemDto
    {
        public int MealId { get; init; }
        public string Name { get; init; } = null!;
        public int Calories { get; init; }
        public int Protein { get; init; }
    }
}
