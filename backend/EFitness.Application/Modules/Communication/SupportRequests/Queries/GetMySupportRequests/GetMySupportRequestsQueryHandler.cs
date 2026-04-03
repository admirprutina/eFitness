using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetMySupportRequests
{
    public sealed class GetMySupportRequestsQueryHandler
        : IRequestHandler<GetMySupportRequestsQuery, PageResult<GetMySupportRequestsQueryDto>>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _currentUser;

        public GetMySupportRequestsQueryHandler(IAppDbContext db, ICurrentUserService currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<PageResult<GetMySupportRequestsQueryDto>> Handle(
            GetMySupportRequestsQuery request,
            CancellationToken ct)
        {
            var currentUserId = _currentUser.GetUserId();
            var currentUserRole = _currentUser.GetRole();

            if (!string.Equals(currentUserRole, "Member", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(currentUserRole, "Trainer", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "SUPPORT_REQUESTS_VIEW_FORBIDDEN",
                    "Only members and trainers can view their support requests.");
            }

            IQueryable<SupportRequestEntity> query = _db.SupportRequests
                .AsNoTracking()
                .Where(x => x.CreatedByUserId == currentUserId);

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                var statusText = request.Status.Trim();

                if (Enum.TryParse<SupportRequestStatus>(statusText, true, out var parsedStatus))
                {
                    var statusValue = parsedStatus;
                    query = query.Where(x => x.Status == statusValue);
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();

                query = query.Where(x =>
                    x.Subject.ToLower().Contains(search));
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt <= request.ToDate.Value);
            }

            if (request.HasReplies.HasValue)
            {
                query = request.HasReplies.Value
                    ? query.Where(x => x.Replies.Any())
                    : query.Where(x => !x.Replies.Any());
            }

            var projected = query
                .OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt)
                .Select(x => new GetMySupportRequestsQueryDto
                {
                    SupportRequestId = x.SupportRequestId,
                    Subject = x.Subject,
                    Status = x.Status.ToString(),
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    RepliesCount = x.Replies.Count
                });

            return await PageResult<GetMySupportRequestsQueryDto>
                .FromQueryableAsync(projected, request.Paging, ct);
        }
    }
}