namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetMyTrainerMemberDetails
{
    public sealed class GetMyTrainerMemberDetailsQuery : IRequest<GetMyTrainerMemberDetailsQueryDto>
    {
        public int MemberId { get; init; }
    }
}