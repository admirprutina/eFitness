using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities.Communication
{
    public class AuditTrailEntity
    {
        [Key]
        public int AuditTrailId { get; set; }

        public string EntityName { get; set; } = null!; 

        public int EntityId { get; set; } 

        public string ActionType { get; set; } = null!;

        public string? FieldName { get; set; }

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }

        public int ChangedByUserId { get; set; }
        public UserEntity ChangedByUser { get; set; } = null!;

        public DateTime ChangedAt { get; set; }
    }
}