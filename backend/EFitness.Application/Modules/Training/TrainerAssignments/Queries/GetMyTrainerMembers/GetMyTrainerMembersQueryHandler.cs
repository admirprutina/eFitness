using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetMyTrainerMembers
{
    public sealed class GetMyTrainerMembersQueryHandler
        : IRequestHandler<GetMyTrainerMembersQuery, PageResult<GetMyTrainerMembersQueryDto>>
    {
        private readonly IAppDbContext _ctx;
        private readonly ICurrentUserService _currentUser;

        public GetMyTrainerMembersQueryHandler(
            IAppDbContext ctx,
            ICurrentUserService currentUser)
        {
            _ctx = ctx;
            _currentUser = currentUser;
        }

        public async Task<PageResult<GetMyTrainerMembersQueryDto>> Handle(
            GetMyTrainerMembersQuery request,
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

            IQueryable<Domain.Entities.TrainerAssignmentEntity> query = _ctx.TrainerAssignments
                .AsNoTracking()
                .Where(x => x.TrainerId == trainerId && x.Status == "Active");

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();

                query = query.Where(x =>
                    (x.Member.User.FirstName + " " + x.Member.User.LastName).ToLower().Contains(search) ||
                    x.Member.User.FirstName.ToLower().Contains(search) ||
                    x.Member.User.LastName.ToLower().Contains(search));
            }

            var projected = query
                .OrderBy(x => x.Member.User.FirstName)
                .ThenBy(x => x.Member.User.LastName)
                .Select(x => new GetMyTrainerMembersQueryDto
                {
                    MemberId = x.MemberId,
                    MemberFullName = x.Member.User.FirstName + " " + x.Member.User.LastName,
                    Height = x.Member.Height,
                    Weight = x.Member.Weight,
                    TrainingGoal = x.Member.TrainingGoal,
                    FitnessPreference = x.Member.FitnessPreference,
                    AssignedAt = x.AssignedAt
                });

            return await PageResult<GetMyTrainerMembersQueryDto>
                .FromQueryableAsync(projected, request.Paging, ct);
        }
    }
}