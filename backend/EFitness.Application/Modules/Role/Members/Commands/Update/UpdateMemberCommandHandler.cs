using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Commands.Update
{
    public class UpdateMemberCommandHandler(IAppDbContext ctx)
        : IRequestHandler<UpdateMemberCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateMemberCommand request, CancellationToken ct)
        {
            var member = await ctx.Members.FirstOrDefaultAsync(x => x.UserId == request.Id, ct);

            if (member is null)
            {
                throw new NotFoundException("Member not found");
            }

            member.TrainingGoal = request.TrainingGoal;

            await ctx.SaveChangesAsync(ct);
            return Unit.Value;
        }
    }
}
