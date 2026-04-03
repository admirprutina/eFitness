using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class PaymentEntity
    {
        [Key]
        public int PaymentId { get; set; }

        public int OrderId { get; set; }                  
        public OrderEntity Order { get; set; } = null!;

        public decimal Amount { get; set; }               
        public string PaymentMethod { get; set; } = null!; 
        public DateTime PaymentDate { get; set; }         
    }
}
