using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Queries.GetById
{
    public class GetMemberByIdQueryHandler(IAppDbContext ctx)
        : IRequestHandler<GetMemberByIdQuery, GetMemberByIdQueryDto>
    {
        public async Task<GetMemberByIdQueryDto> Handle(GetMemberByIdQuery request, CancellationToken ct)
        {
            var memberQuery = ctx.Members.Where(m => m.UserId == request.Id);

            var memberDto = await memberQuery.Select(m => new GetMemberByIdQueryDto
            {
                Id = m.MemberId,
                JoinedAt = m.JoinedAt,
                TrainingGoal = m.TrainingGoal,
                UserId = m.UserId,
            }).FirstOrDefaultAsync(ct);

            if (memberDto is null)
                throw new NotFoundException($"Member with ID={request.Id} not found");

            return memberDto;
        }
    }
}
