namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetMyTrainerMembers
{
    public sealed class GetMyTrainerMembersQuery : BasePagedQuery<GetMyTrainerMembersQueryDto>
    {
        public string? Search { get; init; }
    }
}