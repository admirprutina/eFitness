namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListAvailableMembersForAssignment
{
    public sealed class ListAvailableMembersForAssignmentQueryHandler(
        IAppDbContext ctx)
        : IRequestHandler<ListAvailableMembersForAssignmentQuery, IReadOnlyList<ListAvailableMembersForAssignmentQueryDto>>
    {
        public async Task<IReadOnlyList<ListAvailableMembersForAssignmentQueryDto>> Handle(
            ListAvailableMembersForAssignmentQuery request,
            CancellationToken ct)
        {
            var result = await ctx.Members
                .AsNoTracking()
                .Include(x => x.User)
                .Where(m =>
                    !ctx.TrainerAssignments.Any(a =>
                        a.MemberId == m.MemberId &&
                        a.Status == "Active"))
                .OrderBy(m => m.User.FirstName)
                .ThenBy(m => m.User.LastName)
                .Select(m => new ListAvailableMembersForAssignmentQueryDto
                {
                    MemberId = m.MemberId,
                    FullName = m.User.FirstName + " " + m.User.LastName,
                    Email = m.User.Email
                })
                .ToListAsync(ct);

            return result;
        }
    }
}