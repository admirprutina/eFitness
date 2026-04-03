using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class OrderEntity
    {
        [Key]
        public int OrderId { get; set; }

        public int MemberId { get; set; }                 
        public MemberEntity Member { get; set; } = null!;

        public DateTime OrderedAt { get; set; }           
        public string Status { get; set; } = null!;       
        public decimal TotalPrice { get; set; }           

        public ICollection<PaymentEntity> Payments { get; set; } = new List<PaymentEntity>();
        public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();
    }
}
