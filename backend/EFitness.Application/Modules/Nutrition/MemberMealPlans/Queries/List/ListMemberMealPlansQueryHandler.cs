using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Nutrition.MemberMealPlans.Queries.List
{
    public sealed class ListMemberMealPlansQueryHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService)
        : IRequestHandler<ListMemberMealPlansQuery, PageResult<ListMemberMealPlansQueryDto>>
    {
        public async Task<PageResult<ListMemberMealPlansQueryDto>> Handle(
            ListMemberMealPlansQuery request,
            CancellationToken cancellationToken)
        {
            var currentUserId = currentUserService.GetUserId();
            var currentUserRole = currentUserService.GetRole();

            if (!string.Equals(currentUserRole, "Member", StringComparison.OrdinalIgnoreCase))
                throw new BusinessRuleException(
                    "MEMBER_MEAL_PLANS_FORBIDDEN",
                    "Only members can view their meal plans.");

            var member = await ctx.Members
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, cancellationToken)
                ?? throw new NotFoundException("Member profile was not found.");

            IQueryable<MealPlanAssignmentEntity> q = ctx.MealPlanAssignments
                .AsNoTracking()
                .Include(x => x.MealPlan).ThenInclude(mp => mp.Meals)
                .Where(x => x.MemberId == member.MemberId);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                q = q.Where(x =>
                    x.MealPlan.Name.Contains(search) ||
                    x.MealPlan.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
                q = q.Where(x => x.Status == request.Status);

            if (request.AssignedFrom.HasValue)
                q = q.Where(x => x.AssignedAt >= request.AssignedFrom.Value);

            var sortBy = (request.SortBy ?? "assignedAt").Trim().ToLower();
            var sortDir = (request.SortDir ?? "desc").Trim().ToLower();
            bool desc = sortDir == "desc";

            q = sortBy switch
            {
                "name" =>
                    desc ? q.OrderByDescending(x => x.MealPlan.Name) : q.OrderBy(x => x.MealPlan.Name),
                "duration" =>
                    desc ? q.OrderByDescending(x => x.MealPlan.DurationDays) : q.OrderBy(x => x.MealPlan.DurationDays),
                "status" =>
                    desc ? q.OrderByDescending(x => x.Status) : q.OrderBy(x => x.Status),
                _ =>
                    desc ? q.OrderByDescending(x => x.AssignedAt) : q.OrderBy(x => x.AssignedAt)
            };

            var projected = q.Select(x => new ListMemberMealPlansQueryDto
            {
                AssignmentId = x.AssignmentId,
                MealPlanId = x.MealPlanId,
                Name = x.MealPlan.Name,
                Description = x.MealPlan.Description,
                DurationDays = x.MealPlan.DurationDays,
                MealsCount = x.MealPlan.Meals.Count,
                AssignedAt = x.AssignedAt,
                Status = x.Status,
                Notes = x.Notes
            });

            return await PageResult<ListMemberMealPlansQueryDto>
                .FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}
