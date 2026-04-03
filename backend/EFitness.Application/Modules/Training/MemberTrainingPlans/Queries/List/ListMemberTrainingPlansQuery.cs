namespace EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.List
{
    public sealed class ListMemberTrainingPlansQuery
        : BasePagedQuery<ListMemberTrainingPlansQueryDto>
    {
        public string? Search { get; init; }
    }
}