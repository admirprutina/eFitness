using EFitness.Application.Modules.Role.Members.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EFitness.Application.Modules.Role.Members.Commands.Create
{
    public class CreateMemberCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateMemberCommand, int>
    {
        public async Task<int> Handle(CreateMemberCommand request, CancellationToken ct)
        {

            var fitnessLevel = request.FitnessLevel?.Trim();
            var trainingGoal = request.TrainingGoal?.Trim();

            if (string.IsNullOrWhiteSpace(fitnessLevel))
                throw new ValidationException("Fitness level is required.");

            if (string.IsNullOrWhiteSpace(trainingGoal))
                throw new ValidationException("Training goal is required.");

            bool exists = await ctx.Members
                .AnyAsync(x => x.UserId == request.UserId, ct);

            if (exists)
                throw new ConflictException("Member already exists.");

            var member = new MemberEntity
            {
                JoinedAt = DateTime.Now,
                TrainingGoal = trainingGoal,
            };


            ctx.Members.Add(member);
            await ctx.SaveChangesAsync(ct);


            return member.UserId;
        }
    }
}
