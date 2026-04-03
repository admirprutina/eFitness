namespace EFitness.Application.Modules.Nutrition.MemberMealPlans.Queries.GetById
{
    public sealed class GetMemberMealPlanByIdQuery : IRequest<GetMemberMealPlanByIdQueryDto>
    {
        public int Id { get; set; }
    }
}
