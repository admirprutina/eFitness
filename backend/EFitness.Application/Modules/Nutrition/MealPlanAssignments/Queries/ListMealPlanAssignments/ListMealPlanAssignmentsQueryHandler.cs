using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMealPlanAssignments
{
    public sealed class ListMealPlanAssignmentsQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListMealPlanAssignmentsQuery, PageResult<ListMealPlanAssignmentsQueryDto>>
    {
        public async Task<PageResult<ListMealPlanAssignmentsQueryDto>> Handle(
            ListMealPlanAssignmentsQuery request,
            CancellationToken cancellationToken)
        {
            IQueryable<MealPlanAssignmentEntity> q = ctx.MealPlanAssignments
                .AsNoTracking()
                .Include(x => x.Member).ThenInclude(m => m.User)
                .Include(x => x.MealPlan);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                q = q.Where(x =>
                    (x.Member.User.FirstName + " " + x.Member.User.LastName).Contains(search) ||
                    x.Member.User.Email.Contains(search) ||
                    x.MealPlan.Name.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
                q = q.Where(x => x.Status == request.Status);

            if (request.MemberId.HasValue)
                q = q.Where(x => x.MemberId == request.MemberId.Value);

            var sortBy = (request.SortBy ?? "assignedAt").Trim().ToLower();
            var sortDir = (request.SortDir ?? "desc").Trim().ToLower();
            bool desc = sortDir == "desc";

            q = sortBy switch
            {
                "memberName" =>
                    desc
                        ? q.OrderByDescending(x => x.Member.User.FirstName).ThenByDescending(x => x.Member.User.LastName)
                        : q.OrderBy(x => x.Member.User.FirstName).ThenBy(x => x.Member.User.LastName),

                "mealPlanName" =>
                    desc ? q.OrderByDescending(x => x.MealPlan.Name) : q.OrderBy(x => x.MealPlan.Name),

                "status" =>
                    desc ? q.OrderByDescending(x => x.Status) : q.OrderBy(x => x.Status),

                _ =>
                    desc ? q.OrderByDescending(x => x.AssignedAt) : q.OrderBy(x => x.AssignedAt)
            };

            var projected = q.Select(x => new ListMealPlanAssignmentsQueryDto
            {
                AssignmentId = x.AssignmentId,
                MemberId = x.MemberId,
                MemberFullName = x.Member.User.FirstName + " " + x.Member.User.LastName,
                MemberEmail = x.Member.User.Email,
                MealPlanId = x.MealPlanId,
                MealPlanName = x.MealPlan.Name,
                DurationDays = x.MealPlan.DurationDays,
                AssignedAt = x.AssignedAt,
                Status = x.Status,
                Notes = x.Notes
            });

            return await PageResult<ListMealPlanAssignmentsQueryDto>
                .FromQueryableAsync(projected, request.Paging, cancellationToken);
        }
    }
}
