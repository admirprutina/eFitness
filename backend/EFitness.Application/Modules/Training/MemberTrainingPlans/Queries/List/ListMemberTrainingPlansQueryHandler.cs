using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.List
{
    public sealed class ListMemberTrainingPlansQueryHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService)
        : IRequestHandler<ListMemberTrainingPlansQuery, PageResult<ListMemberTrainingPlansQueryDto>>
    {
        public async Task<PageResult<ListMemberTrainingPlansQueryDto>> Handle(
            ListMemberTrainingPlansQuery request,
            CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Member", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "MEMBER_TRAINING_PLANS_FORBIDDEN",
                    "Only members can view their training plans.");

            var member = await ctx.Members
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, ct);

            if (member is null)
                throw new NotFoundException("Member profile was not found.");

            var query = ctx.TrainingPlans
                .Where(x => x.MemberId == member.MemberId);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(x => x.Name.Contains(search));
            }

            var projectedQuery = query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new ListMemberTrainingPlansQueryDto
                {
                    TrainingPlanId = x.TrainingPlanId,
                    Name = x.Name,
                    TrainerName = x.Trainer.User.FirstName + " " + x.Trainer.User.LastName,
                    DurationDays = x.DurationDays,
                    SessionsCount = x.TrainingPlanSessions.Count
                });

            return await PageResult<ListMemberTrainingPlansQueryDto>
                .FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}