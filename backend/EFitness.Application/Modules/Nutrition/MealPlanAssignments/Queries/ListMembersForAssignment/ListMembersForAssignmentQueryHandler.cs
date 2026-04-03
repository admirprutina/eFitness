using EFitness.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Nutrition.MealPlanAssignments.Queries.ListMembersForAssignment
{
    public sealed class ListMembersForAssignmentQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListMembersForAssignmentQuery, IReadOnlyList<ListMembersForAssignmentQueryDto>>
    {
        public async Task<IReadOnlyList<ListMembersForAssignmentQueryDto>> Handle(
            ListMembersForAssignmentQuery request,
            CancellationToken cancellationToken)
        {
            return await ctx.Members
                .AsNoTracking()
                .Include(x => x.User)
                .OrderBy(m => m.User.FirstName)
                .ThenBy(m => m.User.LastName)
                .Select(m => new ListMembersForAssignmentQueryDto
                {
                    MemberId = m.MemberId,
                    FullName = m.User.FirstName + " " + m.User.LastName,
                    Email = m.User.Email
                })
                .ToListAsync(cancellationToken);
        }
    }
}
