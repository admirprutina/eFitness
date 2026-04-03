using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Notifications.Queries.UnreadNotificationsCount
{
    public sealed class UnreadNotificationsCountQueryHandler
    : IRequestHandler<UnreadNotificationsCountQuery, int>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _currentUser;

        public UnreadNotificationsCountQueryHandler(
            IAppDbContext db,
            ICurrentUserService currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<int> Handle(UnreadNotificationsCountQuery request, CancellationToken ct)
        {
            var userId = _currentUser.GetUserId();

            return await _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .CountAsync(ct);
        }
    }
}
