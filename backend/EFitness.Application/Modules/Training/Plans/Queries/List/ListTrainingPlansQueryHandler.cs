using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Training.Plans.Queries.List
{
    public sealed class ListTrainingPlansQueryHandler(
        IAppDbContext ctx,
        ICurrentUserService currentUserService)
        : IRequestHandler<ListTrainingPlansQuery, PageResult<ListTrainingPlansQueryDto>>
    {
        public async Task<PageResult<ListTrainingPlansQueryDto>> Handle(ListTrainingPlansQuery request, CancellationToken ct)
        {
            var currentUserId = currentUserService.GetUserId();

            var trainer = await ctx.Trainers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == currentUserId, ct);

            if (trainer is null)
                throw new BusinessRuleException("TRAINER_NOT_FOUND", "Trainer not found.");

            IQueryable<TrainingPlanEntity> q = ctx.TrainingPlans
                .AsNoTracking()
                .Include(x => x.Member)
                .ThenInclude(m => m.User)
                .Include(x => x.TrainingPlanSessions)
                .Where(x => x.TrainerId == trainer.TrainerId);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                q = q.Where(x => x.Name.Contains(search));
            }

            if (request.MemberId.HasValue)
            {
                q = q.Where(x => x.MemberId == request.MemberId.Value);
            }

            if (request.SessionId.HasValue)
            {
                q = q.Where(x =>
                    x.TrainingPlanSessions.Any(s => s.SessionId == request.SessionId.Value));
            }

            if (request.MinDurationDays.HasValue)
            {
                q = q.Where(x => x.DurationDays >= request.MinDurationDays.Value);
            }

            if (request.MaxDurationDays.HasValue)
            {
                q = q.Where(x => x.DurationDays <= request.MaxDurationDays.Value);
            }

            var sortBy = (request.SortBy ?? "created").Trim().ToLower();
            var sortDir = (request.SortDir ?? "desc").Trim().ToLower();
            bool desc = sortDir == "desc";

            q = sortBy switch
            {
                "name" =>
                    desc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),

                "duration" =>
                    desc ? q.OrderByDescending(x => x.DurationDays) : q.OrderBy(x => x.DurationDays),

                "member" =>
                    desc
                        ? q.OrderByDescending(x => x.Member.User.FirstName)
                        : q.OrderBy(x => x.Member.User.FirstName),

                _ =>
                    desc
                        ? q.OrderByDescending(x => x.CreatedAtUtc)
                        : q.OrderBy(x => x.CreatedAtUtc)
            };

            var projected = q.Select(x => new ListTrainingPlansQueryDto
            {
                TrainingPlanId = x.TrainingPlanId,
                Name = x.Name,
                Description = x.Description,
                DurationDays = x.DurationDays,
                CreatedAtUtc = x.CreatedAtUtc,

                MemberId = x.MemberId,
                MemberFullName =
                    x.Member.User.FirstName + " " + x.Member.User.LastName,

                SessionCount = x.TrainingPlanSessions.Count
            });

            return await PageResult<ListTrainingPlansQueryDto>
                .FromQueryableAsync(projected, request.Paging, ct);
        }
    }
}