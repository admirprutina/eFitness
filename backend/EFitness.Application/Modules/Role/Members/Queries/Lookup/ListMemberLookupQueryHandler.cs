namespace EFitness.Application.Modules.Role.Members.Queries.Lookup
{
    public sealed class ListMemberLookupQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListMemberLookupQuery, IReadOnlyList<ListMemberLookupQueryDto>>
    {
        public async Task<IReadOnlyList<ListMemberLookupQueryDto>> Handle(ListMemberLookupQuery request, CancellationToken ct)
        {
            var items = await ctx.Members
                .AsNoTracking()
                .OrderBy(x => x.User.FirstName)
                .ThenBy(x => x.User.LastName)
                .Select(x => new ListMemberLookupQueryDto
                {
                    MemberId = x.MemberId,
                    FullName = x.User.FirstName + " " + x.User.LastName
                })
                .ToListAsync(ct);

            return items;
        }
    }
}
