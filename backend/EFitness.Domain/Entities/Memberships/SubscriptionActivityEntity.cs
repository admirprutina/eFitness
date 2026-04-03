using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities.Memberships
{
    public class SubscriptionActivityEntity
    {
        [Key]
        public int ActivityId { get; set; }

        public int SubscriptionId { get; set; }
        public SubscriptionEntity Subscription { get; set; } = null!;

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public string ActivityType { get; set; } = null!; // created, cancelled, expired
        public string Description { get; set; } = null!;
        public DateTime OccurredAt { get; set; }
    }
}
