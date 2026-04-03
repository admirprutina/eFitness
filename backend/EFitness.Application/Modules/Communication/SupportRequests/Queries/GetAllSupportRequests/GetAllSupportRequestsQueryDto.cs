namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetAllSupportRequests
{
    public sealed class GetAllSupportRequestsQueryDto
    {
        public int SupportRequestId { get; set; }

        public string Subject { get; set; } = null!;

        public string Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int RepliesCount { get; set; }

        public int CreatedByUserId { get; set; }
        public string CreatedByName { get; set; } = null!;
    }
}