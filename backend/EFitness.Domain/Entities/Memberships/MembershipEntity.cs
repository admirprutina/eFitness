using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class MembershipEntity
    {
        [Key]
        public string MembershipId { get; set; } = null!; 

        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public string StripePriceId { get; set; } = null!; // Stripe Price ID for checkout

        public ICollection<SubscriptionEntity> Subscriptions { get; set; } = new List<SubscriptionEntity>();
    }
}
