using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Notifications.Commands.DeleteSelected
{
    public class DeleteSelectedCommandHandler : IRequestHandler<DeleteSelectedCommand>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _userContext;

        public DeleteSelectedCommandHandler(
            IAppDbContext db,
            ICurrentUserService userContext)
        {
            _db = db;
            _userContext = userContext;
        }

        public async Task Handle(DeleteSelectedCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            var notifications = _db.Notifications
                .Where(n => request.NotificationIds.Contains(n.NotificationId)
                         && n.UserId == userId);

            _db.Notifications.RemoveRange(notifications);

            await _db.SaveChangesAsync(ct);
        }
    }
}