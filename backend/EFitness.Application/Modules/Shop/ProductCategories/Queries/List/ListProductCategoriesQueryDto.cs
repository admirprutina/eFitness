using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.ProductCategories.Queries.List
{
    public sealed class ListProductCategoriesQueryDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
    }
}

