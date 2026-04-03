namespace EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.GetById
{
    public sealed record GetMemberTrainingPlanByIdQuery : IRequest<GetMemberTrainingPlanByIdQueryDto>
    {
        public int Id { get; init; }
    }
}