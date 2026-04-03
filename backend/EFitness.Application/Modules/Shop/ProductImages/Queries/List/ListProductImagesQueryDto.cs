using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.ProductImages.Queries.List
{
    public class ProductImageListItemDto
    {
        public int ProductImageId { get; set; }
        public string RelativePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
