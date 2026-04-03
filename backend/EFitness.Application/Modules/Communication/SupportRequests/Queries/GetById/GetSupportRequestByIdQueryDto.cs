namespace EFitness.Application.Modules.Communication.SupportRequests.Queries.GetById
{
    public sealed class GetSupportRequestByIdQueryDto
    {
        public int SupportRequestId { get; init; }
        public string Subject { get; init; } = null!;
        public string Description { get; init; } = null!;
        public string Status { get; init; } = null!;
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public string CreatedByFullName { get; init; } = null!;
        public string CreatedByRole { get; init; } = null!;

        public IReadOnlyList<SupportReplyDto> Replies { get; init; } = Array.Empty<SupportReplyDto>();
        public IReadOnlyList<SupportRequestAuditTrailDto> AuditTrail { get; init; } = Array.Empty<SupportRequestAuditTrailDto>();
    }

    public sealed class SupportReplyDto
    {
        public int SupportReplyId { get; init; }
        public string Message { get; init; } = null!;
        public DateTime SentAt { get; init; }
        public string SentByFullName { get; init; } = null!;
        public string SentByRole { get; init; } = null!;
    }

    public sealed class SupportRequestAuditTrailDto
    {
        public int AuditTrailId { get; init; }
        public string ActionType { get; init; } = null!;
        public string? FieldName { get; init; }
        public string? OldValue { get; init; }
        public string? NewValue { get; init; }
        public DateTime ChangedAt { get; init; }
        public string ChangedByFullName { get; init; } = null!;
        public string ChangedByRole { get; init; } = null!;
    }
}