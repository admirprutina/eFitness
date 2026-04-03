using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Queries.List
{
    public sealed class ListMembersQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListMembersQuery, PageResult<ListMembersQueryDto>>
    {
        public async Task<PageResult<ListMembersQueryDto>> Handle(
            ListMembersQuery request,
            CancellationToken ct)
        {
            var memberListQuery = ctx.Members.AsNoTracking();

            if(!string.IsNullOrWhiteSpace(request.Search))
            {
                var searchTerm = request.Search.Trim().ToLower();

                memberListQuery = memberListQuery.Where(x => x.User.FirstName.Contains(searchTerm) || x.User.LastName.Contains(searchTerm));
            }

            var memberProjectedQuery = memberListQuery
                .OrderBy(x => x.User.FirstName)
                .Select(x => new ListMembersQueryDto
                {
                    MemberId = x.MemberId,
                    JoinedAt = x.JoinedAt,
                    TrainingGoal = x.TrainingGoal,
                    UserId = x.UserId,
                });

            return await PageResult<ListMembersQueryDto>.FromQueryableAsync(memberProjectedQuery, request.Paging, ct);
        }
    }
}
