using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using EFitness.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Commands.Create
{
    public sealed class CreateMealPlanAssignmentCommandHandler(
        IAppDbContext ctx,
        INotificationService notificationService)
        : IRequestHandler<CreateMealPlanAssignmentCommand, int>
    {
        public async Task<int> Handle(CreateMealPlanAssignmentCommand request, CancellationToken cancellationToken)
        {
            var memberData = await ctx.Members
                .Where(x => x.MemberId == request.MemberId)
                .Select(x => new { x.MemberId, x.UserId, x.User.FirstName, x.User.LastName })
                .FirstOrDefaultAsync(cancellationToken);

            if (memberData is null)
                throw new ValidationException("Invalid MemberId.");

            var mealPlanExists = await ctx.MealPlans
                .AnyAsync(x => x.MealPlanId == request.MealPlanId, cancellationToken);

            if (!mealPlanExists)
                throw new ValidationException("Invalid MealPlanId.");

            var duplicateActiveExists = await ctx.MealPlanAssignments
                .AnyAsync(x =>
                    x.MemberId == request.MemberId &&
                    x.MealPlanId == request.MealPlanId &&
                    x.Status == "Active", cancellationToken);

            if (duplicateActiveExists)
                throw new BusinessRuleException(
                    "MEAL_PLAN_ASSIGNMENT_ALREADY_EXISTS",
                    "This meal plan is already actively assigned to the selected member.");

            var entity = new MealPlanAssignmentEntity
            {
                MemberId = request.MemberId,
                MealPlanId = request.MealPlanId,
                AssignedAt = DateTime.UtcNow,
                Status = "Active",
                Notes = request.Notes
            };

            ctx.MealPlanAssignments.Add(entity);
            await ctx.SaveChangesAsync(cancellationToken);

            var memberFullName = $"{memberData.FirstName} {memberData.LastName}";

            await notificationService.CreateAsync(
                userId: memberData.UserId,
                title: "Meal Plan Assigned",
                message: $"A new meal plan has been assigned to you.",
                category: NotificationCategory.Workout,
                priority: NotificationPriority.Normal,
                actionUrl: "/member/nutrition",
                ct: cancellationToken);

            return entity.AssignmentId;
        }
    }
}
