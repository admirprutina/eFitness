using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Training.Plans.Commands.Create
{
    public class CreateTrainingPlanCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService,
        INotificationService notificationService)
        : IRequestHandler<CreateTrainingPlanCommand, int>
    {
        public async Task<int> Handle(CreateTrainingPlanCommand request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Trainer", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "TRAINING_PLAN_FORBIDDEN",
                    "Only trainers can create training plans.");

            var trainer = await ctx.Trainers
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, ct);

            if (trainer is null)
                throw new NotFoundException("Trainer profile was not found.");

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
                    "You can create training plans only for members assigned to you.");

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

            var normalizedName = request.Name.Trim();
            var normalizedDescription = request.Description.Trim();

            var plan = new TrainingPlanEntity
            {
                MemberId = request.MemberId,
                TrainerId = trainer.TrainerId,
                Name = normalizedName,
                Description = normalizedDescription,
                DurationDays = request.DurationDays,
                CreatedAtUtc = DateTime.UtcNow,
                TrainingPlanSessions = request.Sessions
                    .Select(x => new TrainingPlanSessionEntity
                    {
                        SessionId = x.SessionId,
                        DayOrder = x.DayOrder,
                        Notes = string.IsNullOrWhiteSpace(x.Notes) ? null : x.Notes.Trim()
                    })
                    .ToList()
            };

            ctx.TrainingPlans.Add(plan);
            await ctx.SaveChangesAsync(ct);

            await notificationService.CreateAsync(
                userId: memberData.UserId,
                title: "New Workout Plan Assigned",
                message: $"Your trainer has assigned you a new workout plan: {plan.Name}.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.High,
                actionUrl: "/member/workouts",
                ct: ct);

            return plan.TrainingPlanId;
        }
    }
}