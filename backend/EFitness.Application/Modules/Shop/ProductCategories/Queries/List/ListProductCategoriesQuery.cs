using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Shop.ProductCategories.Queries.List
{
    public sealed class ListProductCategoriesQuery : IRequest<IReadOnlyList<ListProductCategoriesQueryDto>>
    {
        public bool OnlyActive { get; set; } = true;
    }
}
