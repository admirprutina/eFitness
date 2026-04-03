using EFitness.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Memberships.Memberships.Queries.ListMemberships
{
    public sealed class ListMembershipsQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListMembershipsQuery, List<ListMembershipsQueryDto>>
    {
        public async Task<List<ListMembershipsQueryDto>> Handle(ListMembershipsQuery request, CancellationToken ct)
        {
            var memberships = await ctx.Memberships
            .Select(m => new ListMembershipsQueryDto(
                m.MembershipId,
                m.Name,
                m.Price,
                m.DurationDays,
                m.StripePriceId
            ))
            .ToListAsync(ct);

            return memberships;
        }
    }
}
