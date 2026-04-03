using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Training.TrainerAssignments.Commands.Remove
{
    public sealed class RemoveTrainerAssignmentCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService,
        INotificationService notificationService)
        : IRequestHandler<RemoveTrainerAssignmentCommand>
    {
        public async Task Handle(RemoveTrainerAssignmentCommand request, CancellationToken ct)
        {
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "TRAINER_ASSIGNMENT_REMOVE_FORBIDDEN",
                    "Only admins can remove trainer assignments.");

            var assignmentData = await ctx.TrainerAssignments
                .Where(x => x.AssignmentId == request.Id)
                .Select(x => new
                {
                    Assignment = x,
                    TrainerUserId = x.Trainer.UserId,
                    TrainerFirstName = x.Trainer.User.FirstName,
                    TrainerLastName = x.Trainer.User.LastName,
                    MemberUserId = x.Member.UserId,
                    MemberFirstName = x.Member.User.FirstName,
                    MemberLastName = x.Member.User.LastName
                })
                .FirstOrDefaultAsync(ct);

            if (assignmentData is null)
                throw new NotFoundException("Trainer assignment was not found.");

            if (!string.Equals(assignmentData.Assignment.Status, "Active", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "TRAINER_ASSIGNMENT_NOT_ACTIVE",
                    "Only active trainer assignments can be removed.");

            assignmentData.Assignment.Status = "Inactive";

            await ctx.SaveChangesAsync(ct);

            var trainerFullName = $"{assignmentData.TrainerFirstName} {assignmentData.TrainerLastName}";
            var memberFullName = $"{assignmentData.MemberFirstName} {assignmentData.MemberLastName}";

            await notificationService.CreateAsync(
                userId: assignmentData.TrainerUserId,
                title: "Member Assignment Removed",
                message: $"The member {memberFullName} has been removed from your assignments.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.Normal,
                actionUrl: "/trainer/members",
                ct: ct);

            await notificationService.CreateAsync(
                userId: assignmentData.MemberUserId,
                title: "Trainer Assignment Removed",
                message: $"Your trainer assignment with {trainerFullName} has been removed.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.Normal,
                actionUrl: "/member/profile",
                ct: ct);
        }
    }
}