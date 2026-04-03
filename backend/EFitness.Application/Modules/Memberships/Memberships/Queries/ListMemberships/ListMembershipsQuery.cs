using MediatR;

namespace EFitness.Application.Modules.Memberships.Memberships.Queries.ListMemberships
{
    public sealed record ListMembershipsQuery : IRequest<List<ListMembershipsQueryDto>>;
}
