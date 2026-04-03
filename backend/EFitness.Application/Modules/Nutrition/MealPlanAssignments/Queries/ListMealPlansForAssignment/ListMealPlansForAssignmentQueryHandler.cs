using EFitness.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMealPlansForAssignment
{
    public sealed class ListMealPlansForAssignmentQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListMealPlansForAssignmentQuery, IReadOnlyList<ListMealPlansForAssignmentQueryDto>>
    {
        public async Task<IReadOnlyList<ListMealPlansForAssignmentQueryDto>> Handle(
            ListMealPlansForAssignmentQuery request,
            CancellationToken cancellationToken)
        {
            return await ctx.MealPlans
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new ListMealPlansForAssignmentQueryDto
                {
                    MealPlanId = x.MealPlanId,
                    Name = x.Name,
                    Description = x.Description,
                    DurationDays = x.DurationDays
                })
                .ToListAsync(cancellationToken);
        }
    }
}
