using EFitness.Application.Common.Interfaces;

namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetById
{
    public sealed class GetSupportRequestByIdQueryHandler
        : IRequestHandler<GetSupportRequestByIdQuery, GetSupportRequestByIdQueryDto>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _currentUser;

        public GetSupportRequestByIdQueryHandler(IAppDbContext db, ICurrentUserService currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<GetSupportRequestByIdQueryDto> Handle(GetSupportRequestByIdQuery request, CancellationToken ct)
        {
            var currentUserId = _currentUser.GetUserId();
            var currentUserRole = _currentUser.GetRole();

            var supportRequestMeta = await _db.SupportRequests
                .AsNoTracking()
                .Where(x => x.SupportRequestId == request.Id)
                .Select(x => new
                {
                    x.SupportRequestId,
                    x.CreatedByUserId
                })
                .FirstOrDefaultAsync(ct);

            if (supportRequestMeta is null)
                throw new NotFoundException($"Support request (ID={request.Id}) not found.");

            var isAdmin = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase);

            if (!isAdmin && supportRequestMeta.CreatedByUserId != currentUserId)
            {
                throw new BusinessRuleException(
                    "SUPPORT_REQUEST_VIEW_FORBIDDEN",
                    "You are not allowed to view this support request.");
            }

            var entity = await _db.SupportRequests
                .AsNoTracking()
                .Where(x => x.SupportRequestId == request.Id)
                .Select(x => new GetSupportRequestByIdQueryDto
                {
                    SupportRequestId = x.SupportRequestId,
                    Subject = x.Subject,
                    Description = x.Description,
                    Status = x.Status.ToString(),
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    CreatedByFullName = x.CreatedByUser.FirstName + " " + x.CreatedByUser.LastName,
                    CreatedByRole = x.CreatedByUser.Role.Name,
                    Replies = x.Replies
                        .OrderBy(r => r.SentAt)
                        .Select(r => new SupportReplyDto
                        {
                            SupportReplyId = r.SupportReplyId,
                            Message = r.Message,
                            SentAt = r.SentAt,
                            SentByFullName = r.SentByUser.FirstName + " " + r.SentByUser.LastName,
                            SentByRole = r.SentByUser.Role.Name
                        })
                        .ToList(),
                    AuditTrail = _db.AuditTrails
                        .AsNoTracking()
                        .Where(a =>
                            a.EntityName == "SupportRequest" &&
                            a.EntityId == x.SupportRequestId)
                        .OrderByDescending(a => a.ChangedAt)
                        .Select(a => new SupportRequestAuditTrailDto
                        {
                            AuditTrailId = a.AuditTrailId,
                            ActionType = a.ActionType,
                            FieldName = a.FieldName,
                            OldValue = a.OldValue,
                            NewValue = a.NewValue,
                            ChangedAt = a.ChangedAt,
                            ChangedByFullName = a.ChangedByUser.FirstName + " " + a.ChangedByUser.LastName,
                            ChangedByRole = a.ChangedByUser.Role.Name
                        })
                        .ToList()
                })
                .FirstAsync(ct);

            return entity;
        }
    }
}