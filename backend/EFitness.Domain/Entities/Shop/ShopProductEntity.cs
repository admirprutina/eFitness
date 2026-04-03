using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class ShopProductEntity
    {
        [Key]
        public int ProductId { get; set; }

        public int AdminId { get; set; }
        public AdminEntity Admin { get; set; } = null!;
        public int CategoryId { get; set; }
        public ShopProductCategoryEntity Category { get; set; } = null!;
        public string Name { get; set; } = null!;         
        public string? Description { get; set; } = null!;  
        public decimal Price { get; set; }                
        public int Quantity { get; set; }                 


        public ICollection<OrderItemEntity> OrderItems { get; set; } = new List<OrderItemEntity>();
        public ICollection<ProductImageEntity> Images { get; set; } = new List<ProductImageEntity>();
    }
}
