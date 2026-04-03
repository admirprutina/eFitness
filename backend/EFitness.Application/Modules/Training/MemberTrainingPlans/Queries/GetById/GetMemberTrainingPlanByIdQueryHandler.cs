using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Training.MemberTrainingPlans.Queries.GetById
{
    public sealed class GetMemberTrainingPlanByIdQueryHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService)
        : IRequestHandler<GetMemberTrainingPlanByIdQuery, GetMemberTrainingPlanByIdQueryDto>
    {
        public async Task<GetMemberTrainingPlanByIdQueryDto> Handle(
            GetMemberTrainingPlanByIdQuery request,
            CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Member", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "MEMBER_TRAINING_PLAN_DETAILS_FORBIDDEN",
                    "Only members can view their training plan details.");

            var member = await ctx.Members
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, ct);

            if (member is null)
                throw new NotFoundException("Member profile was not found.");

            var plan = await ctx.TrainingPlans
                .Where(x => x.TrainingPlanId == request.Id && x.MemberId == member.MemberId)
                .Select(x => new GetMemberTrainingPlanByIdQueryDto
                {
                    TrainingPlanId = x.TrainingPlanId,
                    Name = x.Name,
                    Description = x.Description,
                    DurationDays = x.DurationDays,
                    TrainerName = x.Trainer.User.FirstName + " " + x.Trainer.User.LastName,
                    Sessions = x.TrainingPlanSessions
                        .OrderBy(s => s.DayOrder)
                        .Select(s => new GetMemberTrainingPlanByIdSessionDto
                        {
                            TrainingPlanSessionId = s.TrainingPlanSessionId,
                            SessionId = s.SessionId,
                            Name = s.Session.Name,
                            Description = s.Session.Description,
                            DefaultDurationMinutes = s.Session.DefaultDurationMinutes,
                            DayOrder = s.DayOrder,
                            Notes = s.Notes
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(ct);

            if (plan is null)
                throw new NotFoundException("Training plan was not found.");

            return plan;
        }
    }
}