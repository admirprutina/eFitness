using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Training.Plans.Commands.Update
{
    public class UpdateTrainingPlanCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService,
        INotificationService notificationService)
        : IRequestHandler<UpdateTrainingPlanCommand>
    {
        public async Task Handle(UpdateTrainingPlanCommand request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Trainer", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "TRAINING_PLAN_UPDATE_FORBIDDEN",
                    "Only trainers can update training plans.");

            var trainer = await ctx.Trainers
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, ct);

            if (trainer is null)
                throw new NotFoundException("Trainer profile was not found.");

            var plan = await ctx.TrainingPlans
                .Include(x => x.TrainingPlanSessions)
                .FirstOrDefaultAsync(x => x.TrainingPlanId == request.Id, ct);

            if (plan is null)
                throw new NotFoundException("Training plan was not found.");

            if (plan.TrainerId != trainer.TrainerId)
                throw new BusinessRuleException(
                    "TRAINING_PLAN_UPDATE_FORBIDDEN",
                    "You can update only your own training plans.");

            var memberData = await ctx.Members
                .Where(x => x.MemberId == request.MemberId)
                .Select(x => new
                {
                    x.MemberId,
                    x.UserId
                })
                .FirstOrDefaultAsync(ct);

            if (memberData is null)
                throw new ValidationException("Invalid MemberId.");

            var trainerAssignmentExists = await ctx.TrainerAssignments
                .AnyAsync(x =>
                    x.TrainerId == trainer.TrainerId &&
                    x.MemberId == request.MemberId &&
                    x.Status == "Active", ct);

            if (!trainerAssignmentExists)
                throw new BusinessRuleException(
                    "TRAINER_MEMBER_NOT_ASSIGNED",
                    "You can update training plans only for members assigned to you.");

            var requestedSessionIds = request.Sessions
                .Select(x => x.SessionId)
                .Distinct()
                .ToList();

            var existingSessionIds = await ctx.TrainingSessions
                .Where(x => requestedSessionIds.Contains(x.SessionId))
                .Select(x => x.SessionId)
                .ToListAsync(ct);

            var missingSessionIds = requestedSessionIds
                .Except(existingSessionIds)
                .ToList();

            if (missingSessionIds.Count != 0)
                throw new ValidationException("One or more selected training sessions do not exist.");

            plan.MemberId = request.MemberId;
            plan.Name = request.Name.Trim();
            plan.Description = request.Description.Trim();
            plan.DurationDays = request.DurationDays;

            ctx.TrainingPlanSessions.RemoveRange(plan.TrainingPlanSessions);

            plan.TrainingPlanSessions = request.Sessions
                .Select(x => new TrainingPlanSessionEntity
                {
                    TrainingPlanId = plan.TrainingPlanId,
                    SessionId = x.SessionId,
                    DayOrder = x.DayOrder,
                    Notes = string.IsNullOrWhiteSpace(x.Notes) ? null : x.Notes.Trim()
                })
                .ToList();

            await ctx.SaveChangesAsync(ct);

            await notificationService.CreateAsync(
                userId: memberData.UserId,
                title: "Workout Plan Updated",
                message: $"Your trainer has updated your workout plan: {plan.Name}.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.Normal,
                actionUrl: "/member/workouts",
                ct: ct);
        }
    }
}