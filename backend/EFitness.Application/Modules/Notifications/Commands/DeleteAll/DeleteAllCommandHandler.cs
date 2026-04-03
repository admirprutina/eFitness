using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Notifications.Commands.DeleteAll
{
    public class DeleteAllCommandHandler : IRequestHandler<DeleteAllCommand>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _userContext;

        public DeleteAllCommandHandler(
            IAppDbContext db,
            ICurrentUserService userContext)
        {
            _db = db;
            _userContext = userContext;
        }

        public async Task Handle(DeleteAllCommand request, CancellationToken ct)
        {
            var userId = _userContext.GetUserId();

            var notifications = _db.Notifications
                .Where(n => n.UserId == userId);

            _db.Notifications.RemoveRange(notifications);

            await _db.SaveChangesAsync(ct);
        }
    }
}
