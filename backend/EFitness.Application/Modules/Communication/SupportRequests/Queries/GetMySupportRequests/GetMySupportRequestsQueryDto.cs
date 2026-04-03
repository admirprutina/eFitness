namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetMySupportRequests
{
    public sealed class GetMySupportRequestsQueryDto
    {
        public int SupportRequestId { get; init; }
        public string Subject { get; init; } = null!;
        public string Status { get; init; } = null!;
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public int RepliesCount { get; init; }
    }
}