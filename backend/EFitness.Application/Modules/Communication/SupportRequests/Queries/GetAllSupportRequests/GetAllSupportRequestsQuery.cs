using EFitness.Application.Common;

namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetAllSupportRequests
{
    public sealed class GetAllSupportRequestsQuery
        : BasePagedQuery<GetAllSupportRequestsQueryDto>
    {
        public string? Status { get; init; }
        public string? Search { get; init; }

        public int? CreatedByUserId { get; init; }

        public DateTime? FromDate { get; init; }
        public DateTime? ToDate { get; init; }
    }
}