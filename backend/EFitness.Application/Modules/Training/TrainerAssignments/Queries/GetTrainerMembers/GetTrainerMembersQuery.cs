namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetTrainerMembers
{
    public sealed class GetTrainerMembersQuery : IRequest<IReadOnlyList<GetTrainerMembersQueryDto>>
    {
        public int TrainerId { get; init; }
    }
}