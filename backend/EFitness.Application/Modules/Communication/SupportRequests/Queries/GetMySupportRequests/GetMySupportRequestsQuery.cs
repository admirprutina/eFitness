namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetMySupportRequests
{
    public sealed class GetMySupportRequestsQuery : BasePagedQuery<GetMySupportRequestsQueryDto>
    {
        public string? Status { get; init; }
        public string? Search { get; init; }
        public DateTime? FromDate { get; init; }
        public DateTime? ToDate { get; init; }
        public bool? HasReplies { get; init; }
    }
}