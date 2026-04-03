using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities.Communication;
using EFitness.Domain.Enums;

namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetAllSupportRequests
{
    public sealed class GetAllSupportRequestsQueryHandler
        : IRequestHandler<GetAllSupportRequestsQuery, PageResult<GetAllSupportRequestsQueryDto>>
    {
        private readonly IAppDbContext _db;
        private readonly ICurrentUserService _currentUser;

        public GetAllSupportRequestsQueryHandler(
            IAppDbContext db,
            ICurrentUserService currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<PageResult<GetAllSupportRequestsQueryDto>> Handle(
            GetAllSupportRequestsQuery request,
            CancellationToken ct)
        {
            var currentUserRole = _currentUser.GetRole();

            if (!string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new BusinessRuleException(
                    "SUPPORT_REQUESTS_VIEW_FORBIDDEN",
                    "Only admins can view all support requests.");
            }

            IQueryable<SupportRequestEntity> query = _db.SupportRequests
                .AsNoTracking();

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

            if (request.CreatedByUserId.HasValue)
            {
                query = query.Where(x => x.CreatedByUserId == request.CreatedByUserId.Value);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt <= request.ToDate.Value);
            }

            var projected = query
                .OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt)
                .Select(x => new GetAllSupportRequestsQueryDto
                {
                    SupportRequestId = x.SupportRequestId,
                    Subject = x.Subject,
                    Status = x.Status.ToString(),
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt,
                    RepliesCount = x.Replies.Count,
                    CreatedByUserId = x.CreatedByUserId,
                    CreatedByName = x.CreatedByUser.FirstName + " " + x.CreatedByUser.LastName
                });

            return await PageResult<GetAllSupportRequestsQueryDto>
                .FromQueryableAsync(projected, request.Paging, ct);
        }
    }
}