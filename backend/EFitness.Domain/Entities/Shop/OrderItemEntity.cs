using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class OrderItemEntity
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public OrderEntity Order { get; set; } = null!;

        public int ProductId { get; set; }
        public ShopProductEntity Product { get; set; } = null!;

        public int Quantity { get; set; }                 
        public decimal Price { get; set; }                
    }
}
