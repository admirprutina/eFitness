using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Shop.Orders.Queries.GetById
{
    public class GetOrderByIdQuery : IRequest<GetOrderByIdQueryDto>
    {
        public int Id { get; set; }
    }
}
