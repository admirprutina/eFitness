using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.Products.Queries.List
{
    public sealed class ListProductsQueryDto
    {
        public int ProductId { get; init; }
        public string Name { get; init; } = null!;
        public string? Description { get; init; }
        public decimal Price { get; init; }
        public int Quantity { get; init; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; } = null!;
        public string? PrimaryImageRelativePath { get; init; }
    }
}
