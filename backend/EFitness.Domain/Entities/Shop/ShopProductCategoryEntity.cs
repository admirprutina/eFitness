using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class ShopProductCategoryEntity
    {
        [Key]
        public int CategoryId { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ShopProductEntity> Products { get; set; } = new List<ShopProductEntity>();
    }
}







