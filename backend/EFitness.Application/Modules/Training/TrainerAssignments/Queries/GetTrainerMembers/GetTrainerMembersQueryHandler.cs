namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.GetTrainerMembers
{
    public sealed class GetTrainerMembersQueryHandler(
        IAppDbContext ctx)
        : IRequestHandler<GetTrainerMembersQuery, IReadOnlyList<GetTrainerMembersQueryDto>>
    {
        public async Task<IReadOnlyList<GetTrainerMembersQueryDto>> Handle(
            GetTrainerMembersQuery request,
            CancellationToken ct)
        {
            var trainerExists = await ctx.Trainers
                .AnyAsync(x => x.TrainerId == request.TrainerId, ct);

            if (!trainerExists)
                throw new ValidationException("Invalid TrainerId.");

            var result = await ctx.TrainerAssignments
                .AsNoTracking()
                .Include(x => x.Member)
                .ThenInclude(x => x.User)
                .Where(x =>
                    x.TrainerId == request.TrainerId &&
                    x.Status == "Active")
                .OrderBy(x => x.Member.User.FirstName)
                .ThenBy(x => x.Member.User.LastName)
                .Select(x => new GetTrainerMembersQueryDto
                {
                    AssignmentId = x.AssignmentId,
                    MemberId = x.MemberId,
                    MemberFullName =
                        x.Member.User.FirstName + " " + x.Member.User.LastName,
                    Email = x.Member.User.Email,
                    AssignedAt = x.AssignedAt,
                    Status = x.Status
                })
                .ToListAsync(ct);

            return result;
        }
    }
}