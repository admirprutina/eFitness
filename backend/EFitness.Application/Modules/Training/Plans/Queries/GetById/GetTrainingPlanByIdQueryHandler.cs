using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Training.Plans.Queries.GetById
{
    public class GetTrainingPlanByIdQueryHandler(IAppDbContext ctx, ICurrentUserService currentUserService)
        : IRequestHandler<GetTrainingPlanByIdQuery, GetTrainingPlanByIdQueryDto>
    {
        public async Task<GetTrainingPlanByIdQueryDto> Handle(GetTrainingPlanByIdQuery request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();

            var trainer = await ctx.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, ct);

            if (trainer is null)
                throw new BusinessRuleException("TRAINER_NOT_FOUND", "Trainer not found.");

            var dto = await ctx.TrainingPlans
                .AsNoTracking()
                .Where(x => x.TrainerId == trainer.TrainerId && x.TrainingPlanId == request.Id)
                .Select(x => new GetTrainingPlanByIdQueryDto
                {
                    TrainingPlanId = x.TrainingPlanId,
                    MemberId = x.MemberId,
                    MemberFullName = x.Member.User.FirstName + " " + x.Member.User.LastName,
                    TrainerId = x.TrainerId,
                    Name = x.Name,
                    Description = x.Description,
                    DurationDays = x.DurationDays,
                    CreatedAtUtc = x.CreatedAtUtc,
                    Sessions = x.TrainingPlanSessions
                        .OrderBy(s => s.DayOrder)
                        .Select(s => new GetTrainingPlanByIdSessionDto
                        {
                            SessionId = s.SessionId,
                            SessionName = s.Session.Name,
                            Description = s.Session.Description,
                            DefaultDurationMinutes = s.Session.DefaultDurationMinutes,
                            DayOrder = s.DayOrder,
                            Notes = s.Notes
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(ct);

            if (dto is null)
                throw new NotFoundException($"Training plan with ID={request.Id} not found.");

            return dto;
        }
    }
}