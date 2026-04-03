using EFitness.Application.Abstractions;
using EFitness.Application.Common;
using EFitness.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace EFitness.Application.Modules.Notifications.Queries.GetMyNotifications;

public sealed class GetMyNotificationsQueryHandler
    : IRequestHandler<GetMyNotificationsQuery, PageResult<GetMyNotificationsQueryDto>>
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public GetMyNotificationsQueryHandler(IAppDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<PageResult<GetMyNotificationsQueryDto>> Handle(GetMyNotificationsQuery request, CancellationToken ct)
    {
        var userId = _currentUser.GetUserId();

        IQueryable<NotificationEntity> query = _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId);

        if (string.Equals(request.Filter, "unread", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(n => !n.IsRead);
        }

        var projected = query
            .OrderByDescending(n => n.SentAt)
            .Select(n => new GetMyNotificationsQueryDto
            {
                NotificationId = n.NotificationId,
                Title = n.Title,
                Message = n.Message,
                SentAt = n.SentAt,
                IsRead = n.IsRead,
                Category = n.Category.ToString(),
                Priority = n.Priority.ToString(),
                ActionUrl = n.ActionUrl
            });

        return await PageResult<GetMyNotificationsQueryDto>
            .FromQueryableAsync(projected, request.Paging, ct);
    }
}