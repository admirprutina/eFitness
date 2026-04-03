using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Shop.ProductImages.Queries.List
{
    public class ListProductImagesQuery : IRequest<IReadOnlyList<ProductImageListItemDto>>
    {
        public int ProductId { get; set; }
    }
}
