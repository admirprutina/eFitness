using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Training.Sessions.Queries.List
{
    public sealed class ListTrainingSessionsQueryHandler
        : IRequestHandler<ListTrainingSessionsQuery, IReadOnlyList<ListTrainingSessionsQueryDto>>
    {
        private readonly IAppDbContext _dbContext;

        public ListTrainingSessionsQueryHandler(IAppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<ListTrainingSessionsQueryDto>> Handle(
            ListTrainingSessionsQuery request,
            CancellationToken cancellationToken)
        {
            return await _dbContext.TrainingSessions
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new ListTrainingSessionsQueryDto
                {
                    SessionId = x.SessionId,
                    Name = x.Name,
                    DefaultDurationMinutes = x.DefaultDurationMinutes
                })
                .ToListAsync(cancellationToken);
        }
    }
}