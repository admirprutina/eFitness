using System;
using System.ComponentModel.DataAnnotations;

namespace EFitness.Domain.Entities
{
    public class ProductImageEntity
    {
        [Key]
        public int ProductImageId { get; set; }

        public int ProductId { get; set; }
        public ShopProductEntity Product { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string RelativePath { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = null!;

        public long SizeBytes { get; set; }

        public bool IsPrimary { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
