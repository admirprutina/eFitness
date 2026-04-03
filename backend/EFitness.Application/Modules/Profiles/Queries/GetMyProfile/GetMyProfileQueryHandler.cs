using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Profile.Queries.GetMyProfile
{
    public sealed class GetMyProfileQueryHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUser)
        : IRequestHandler<GetMyProfileQuery, GetMyProfileQueryDto>
    {
        public async Task<GetMyProfileQueryDto> Handle(GetMyProfileQuery request, CancellationToken ct)
        {
            var userId = currentUser.GetUserId();

            var user = await ctx.Users
                .Include(x => x.Role)
                .Include(x => x.Member)
                .Include(x => x.Trainer)
                .Include(x => x.Admin)
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (user is null)
                throw new NotFoundException($"User with ID={userId} not found.");

            return new GetMyProfileQueryDto
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                RegisteredAt = user.RegisteredAt,
                IsActive = user.IsActive,
                Role = user.Role.Name,

                // Member
                MemberId = user.Member?.MemberId,
                JoinedAt = user.Member?.JoinedAt,
                TrainingGoal = user.Member?.TrainingGoal,
                Height = user.Member?.Height,
                Weight = user.Member?.Weight,
                FitnessPreference = user.Member?.FitnessPreference,

                // Trainer
                TrainerId = user.Trainer?.TrainerId,
                Specialization = user.Trainer?.Specialization,
                Experience = user.Trainer?.Experience,
                Certificates = user.Trainer?.Certificates,
                Education = user.Trainer?.Education,

                // Admin
                AdminId = user.Admin?.AdminId,
                Position = user.Admin?.Position,
                Department = user.Admin?.Department
            };
        }
    }
}