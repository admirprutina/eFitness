using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using EFitness.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Training.TrainerAssignments.Commands.Create
{
    public sealed class CreateTrainerAssignmentCommandHandler(
        IAppDbContext ctx,
        INotificationService notificationService)
        : IRequestHandler<CreateTrainerAssignmentCommand, int>
    {
        public async Task<int> Handle(CreateTrainerAssignmentCommand request, CancellationToken ct)
        {
            var trainerData = await ctx.Trainers
                .Where(x => x.TrainerId == request.TrainerId)
                .Select(x => new
                {
                    x.TrainerId,
                    x.UserId,
                    x.User.FirstName,
                    x.User.LastName
                })
                .FirstOrDefaultAsync(ct);

            if (trainerData is null)
                throw new ValidationException("Invalid TrainerId.");

            var memberData = await ctx.Members
                .Where(x => x.MemberId == request.MemberId)
                .Select(x => new
                {
                    x.MemberId,
                    x.UserId,
                    x.User.FirstName,
                    x.User.LastName
                })
                .FirstOrDefaultAsync(ct);

            if (memberData is null)
                throw new ValidationException("Invalid MemberId.");

            var duplicateActiveAssignmentExists = await ctx.TrainerAssignments
                .AnyAsync(x =>
                    x.TrainerId == request.TrainerId &&
                    x.MemberId == request.MemberId &&
                    x.Status == "Active", ct);

            if (duplicateActiveAssignmentExists)
                throw new BusinessRuleException(
                    "TRAINER_ASSIGNMENT_ALREADY_EXISTS",
                    "This member is already actively assigned to the selected trainer.");

            var memberAlreadyHasActiveTrainer = await ctx.TrainerAssignments
                .AnyAsync(x =>
                    x.MemberId == request.MemberId &&
                    x.Status == "Active", ct);

            if (memberAlreadyHasActiveTrainer)
                throw new BusinessRuleException(
                    "MEMBER_ALREADY_ASSIGNED",
                    "This member already has an active trainer assignment.");

            var entity = new TrainerAssignmentEntity
            {
                TrainerId = request.TrainerId,
                MemberId = request.MemberId,
                AssignedAt = DateTime.UtcNow,
                Status = "Active"
            };

            ctx.TrainerAssignments.Add(entity);
            await ctx.SaveChangesAsync(ct);

            var trainerFullName = $"{trainerData.FirstName} {trainerData.LastName}";
            var memberFullName = $"{memberData.FirstName} {memberData.LastName}";

            await notificationService.CreateAsync(
                userId: trainerData.UserId,
                title: "New Member Assigned",
                message: $"A new member has been assigned to you: {memberFullName}.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.High,
                actionUrl: "/trainer/members",
                ct: ct);

            await notificationService.CreateAsync(
                userId: memberData.UserId,
                title: "Trainer Assigned",
                message: $"A trainer has been assigned to you: {trainerFullName}.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.High,
                actionUrl: "/member/profile",
                ct: ct);

            return entity.AssignmentId;
        }
    }
}