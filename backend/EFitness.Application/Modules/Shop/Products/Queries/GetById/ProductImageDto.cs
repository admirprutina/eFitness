using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.Products.Queries.GetById
{
    public class ProductImageDto
    {
        public int Id { get; init; }
        public string RelativePath { get; init; } = null!;
        public bool IsPrimary { get; init; }
    }
}
