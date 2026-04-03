using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Nutrition.MemberMealPlans.Queries.GetById
{
    public sealed class GetMemberMealPlanByIdQueryHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService)
        : IRequestHandler<GetMemberMealPlanByIdQuery, GetMemberMealPlanByIdQueryDto>
    {
        public async Task<GetMemberMealPlanByIdQueryDto> Handle(
            GetMemberMealPlanByIdQuery request,
            CancellationToken cancellationToken)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Member", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "MEMBER_MEAL_PLAN_DETAILS_FORBIDDEN",
                    "Only members can view their meal plan details.");

            var member = await ctx.Members
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, cancellationToken)
                ?? throw new NotFoundException("Member profile was not found.");

            var assignment = await ctx.MealPlanAssignments
                .Where(x => x.AssignmentId == request.Id && x.MemberId == member.MemberId)
                .Select(x => new GetMemberMealPlanByIdQueryDto
                {
                    AssignmentId = x.AssignmentId,
                    MealPlanId = x.MealPlanId,
                    Name = x.MealPlan.Name,
                    Description = x.MealPlan.Description,
                    DurationDays = x.MealPlan.DurationDays,
                    AssignedAt = x.AssignedAt,
                    Status = x.Status,
                    Notes = x.Notes,
                    Meals = x.MealPlan.Meals
                        .OrderBy(m => m.Name)
                        .Select(m => new MealItemDto
                        {
                            MealId = m.MealId,
                            Name = m.Name,
                            Calories = m.Calories,
                            Protein = m.Protein
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Meal plan assignment was not found.");

            return assignment;
        }
    }
}
