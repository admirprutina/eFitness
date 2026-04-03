using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.Products.Queries.GetById
{
    public class GetProductByIdQuery : IRequest<GetProductByIdQueryDto>
    {
        public int Id { get; set; }
    }
}
