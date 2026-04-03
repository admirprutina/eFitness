using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Commands.Remove
{
    public sealed class RemoveMealPlanAssignmentCommandHandler(
        IAppDbContext ctx,
        INotificationService notificationService)
        : IRequestHandler<RemoveMealPlanAssignmentCommand>
    {
        public async Task Handle(RemoveMealPlanAssignmentCommand request, CancellationToken cancellationToken)
        {
            var assignmentData = await ctx.MealPlanAssignments
                .Where(x => x.AssignmentId == request.Id)
                .Select(x => new
                {
                    Assignment = x,
                    MemberUserId = x.Member.UserId,
                    MemberFirstName = x.Member.User.FirstName,
                    MemberLastName = x.Member.User.LastName,
                    MealPlanName = x.MealPlan.Name
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (assignmentData is null)
                throw new NotFoundException("Meal plan assignment was not found.");

            if (!string.Equals(assignmentData.Assignment.Status, "Active", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "MEAL_PLAN_ASSIGNMENT_NOT_ACTIVE",
                    "Only active meal plan assignments can be removed.");

            assignmentData.Assignment.Status = "Inactive";

            await ctx.SaveChangesAsync(cancellationToken);

            await notificationService.CreateAsync(
                userId: assignmentData.MemberUserId,
                title: "Meal Plan Assignment Removed",
                message: $"Your meal plan assignment for '{assignmentData.MealPlanName}' has been removed.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.Normal,
                actionUrl: "/member/nutrition",
                ct: cancellationToken);
        }
    }
}
