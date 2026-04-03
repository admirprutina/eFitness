using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetMyTrainerMemberDetails
{
    public sealed class GetMyTrainerMemberDetailsQueryHandler
        : IRequestHandler<GetMyTrainerMemberDetailsQuery, GetMyTrainerMemberDetailsQueryDto>
    {
        private readonly IAppDbContext _ctx;
        private readonly ICurrentUserService _currentUser;

        public GetMyTrainerMemberDetailsQueryHandler(
            IAppDbContext ctx,
            ICurrentUserService currentUser)
        {
            _ctx = ctx;
            _currentUser = currentUser;
        }

        public async Task<GetMyTrainerMemberDetailsQueryDto> Handle(
            GetMyTrainerMemberDetailsQuery request,
            CancellationToken ct)
        {
            var userId = _currentUser.GetUserId();

            var trainerId = await _ctx.Trainers
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(x => x.TrainerId)
                .FirstOrDefaultAsync(ct);

            if (trainerId == 0)
                throw new ValidationException("Trainer profile not found.");

            var result = await _ctx.TrainerAssignments
                .AsNoTracking()
                .Where(x =>
                    x.TrainerId == trainerId &&
                    x.MemberId == request.MemberId &&
                    x.Status == "Active")
                .Select(x => new GetMyTrainerMemberDetailsQueryDto
                {
                    MemberId = x.MemberId,
                    MemberFullName = x.Member.User.FirstName + " " + x.Member.User.LastName,
                    Height = x.Member.Height,
                    Weight = x.Member.Weight,
                    TrainingGoal = x.Member.TrainingGoal,
                    FitnessPreference = x.Member.FitnessPreference,
                    JoinedAt = x.Member.JoinedAt,
                    AssignedAt = x.AssignedAt
                })
                .FirstOrDefaultAsync(ct);

            if (result is null)
                throw new ValidationException("Assigned member not found.");

            return result;
        }
    }
}