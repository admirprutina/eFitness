using EFitness.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class StripeSubscriptionEntity : BaseEntity
    {
        [Key]
        public int StripeSubscriptionId { get; set; }

        public int SubscriptionId { get; set; }
        public SubscriptionEntity Subscription { get; set; } = null!;

        public string StripeSubscriptionId_External { get; set; } = null!; // Stripe subscription ID (sub_xxx)
        public string StripeCustomerId { get; set; } = null!; // Stripe customer ID (cus_xxx)
        public string StripePriceId { get; set; } = null!; // Stripe price ID (price_xxx)

        public string Status { get; set; } = null!; // active, past_due, canceled, unpaid, incomplete, incomplete_expired, trialing
        public DateTime CurrentPeriodStart { get; set; }
        public DateTime CurrentPeriodEnd { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? CancelledAtPeriodEnd { get; set; }
        public bool CancelAtPeriodEnd { get; set; } = false;

        public decimal Amount { get; set; } // Amount in cents
        public string Currency { get; set; } = "usd";
        public int BillingCycleDays { get; set; } // Billing cycle in days (e.g., 30, 365)

        public string? FailureReason { get; set; } // Reason for cancellation or failure
    }
}
