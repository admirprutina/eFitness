using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Profiles.Commands.Update
{
    public sealed class UpdateMyProfileCommandHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUser)
        : IRequestHandler<UpdateMyProfileCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateMyProfileCommand request, CancellationToken ct)
        {
            var userId = currentUser.GetUserId();
            var role = currentUser.GetRole();

            var user = await ctx.Users
                .Include(x => x.Member)
                .Include(x => x.Trainer)
                .Include(x => x.Admin)
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (user is null)
                throw new NotFoundException($"User with ID={userId} not found.");

            if (role == "Member")
            {
                if (user.Member is null)
                    throw new NotFoundException("Member profile not found.");

                user.Member.Height = request.Height;
                user.Member.Weight = request.Weight;

                if (request.FitnessPreference is not null)
                    user.Member.FitnessPreference = request.FitnessPreference;

                if (request.TrainingGoal is not null)
                    user.Member.TrainingGoal = request.TrainingGoal;
            }
            else if (role == "Trainer")
            {
                if (user.Trainer is null)
                    throw new NotFoundException("Trainer profile not found.");

                if (request.Specialization is not null)
                    user.Trainer.Specialization = request.Specialization;

                if (request.Experience is not null)
                    user.Trainer.Experience = request.Experience;

                if (request.Certificates is not null)
                    user.Trainer.Certificates = request.Certificates;

                if (request.Education is not null)
                    user.Trainer.Education = request.Education;
            }
            else if (role == "Admin")
            {
                if (user.Admin is null)
                    throw new NotFoundException("Admin profile not found.");

                if (request.Position is not null)
                    user.Admin.Position = request.Position;

                if (request.Department is not null)
                    user.Admin.Department = request.Department;
            }
            else
            {
                throw new BusinessRuleException("invalid_role", "Current user role is not allowed to update profile.");
            }

            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}