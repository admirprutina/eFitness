using EFitness.Application.Abstractions;
using EFitness.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Notifications.Commands.MarkAsRead;

public sealed class MarkNotificationAsReadCommandHandler
    : IRequestHandler<MarkNotificationAsReadCommand>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public MarkNotificationAsReadCommandHandler(IAppDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task Handle(MarkNotificationAsReadCommand request, CancellationToken ct)
    {
        var userId = _currentUser.GetUserId();

        var notification = await _db.Notifications
            .FirstOrDefaultAsync(n => n.NotificationId == request.NotificationId && n.UserId == userId, ct);

        if (notification is null)
            throw new KeyNotFoundException("Notification not found.");

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
        }
    }
}