using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class SubscriptionEntity
    {
        [Key]
        public int SubscriptionId { get; set; }

        public string MembershipId { get; set; } = null!; // Stripe Product ID
        public MembershipEntity Membership { get; set; } = null!;

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = null!;

        public DateTime? Reminder24hSentAt { get; set; }
    }
}
