using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Commands.Delete
{
    public class DeleteMemberCommandHandler(IAppDbContext ctx) 
        : IRequestHandler<DeleteMemberCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteMemberCommand request, CancellationToken ct)
        {
            var product = await ctx.Members.FirstOrDefaultAsync(x => x.UserId == request.Id, ct);

            if (product is null)
                throw new NotFoundException("Member not found");

            ctx.Members.Remove(product);
            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
