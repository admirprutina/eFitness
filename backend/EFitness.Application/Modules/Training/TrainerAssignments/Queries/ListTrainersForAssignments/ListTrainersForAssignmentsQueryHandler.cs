namespace EFitness.Application.Modules.Training.TrainerAssignments.Queries.ListTrainers
{
    public sealed class ListTrainersForAssignmentsQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListTrainersForAssignmentsQuery, PageResult<ListTrainersForAssignmentsQueryDto>>
    {
        public async Task<PageResult<ListTrainersForAssignmentsQueryDto>> Handle(
            ListTrainersForAssignmentsQuery request,
            CancellationToken ct)
        {
            IQueryable<TrainerEntity> q = ctx.Trainers
                .AsNoTracking()
                .Include(x => x.User)
                .Include(x => x.TrainerAssignments);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                q = q.Where(x =>
                    (x.User.FirstName + " " + x.User.LastName).Contains(search) ||
                    x.User.Email.Contains(search) ||
                    x.Specialization.Contains(search));
            }

            var sortBy = (request.SortBy ?? "name").Trim().ToLower();
            var sortDir = (request.SortDir ?? "asc").Trim().ToLower();
            bool desc = sortDir == "desc";

            q = sortBy switch
            {
                "email" =>
                    desc ? q.OrderByDescending(x => x.User.Email) : q.OrderBy(x => x.User.Email),

                "specialization" =>
                    desc ? q.OrderByDescending(x => x.Specialization) : q.OrderBy(x => x.Specialization),

                "members" =>
                    desc
                        ? q.OrderByDescending(x => x.TrainerAssignments.Count(a => a.Status == "Active"))
                        : q.OrderBy(x => x.TrainerAssignments.Count(a => a.Status == "Active")),

                _ =>
                    desc
                        ? q.OrderByDescending(x => x.User.FirstName).ThenByDescending(x => x.User.LastName)
                        : q.OrderBy(x => x.User.FirstName).ThenBy(x => x.User.LastName)
            };

            var projected = q.Select(x => new ListTrainersForAssignmentsQueryDto
            {
                TrainerId = x.TrainerId,
                FullName = x.User.FirstName + " " + x.User.LastName,
                Email = x.User.Email,
                Specialization = x.Specialization,
                ActiveMembersCount = x.TrainerAssignments.Count(a => a.Status == "Active")
            });

            return await PageResult<ListTrainersForAssignmentsQueryDto>
                .FromQueryableAsync(projected, request.Paging, ct);
        }
    }
}