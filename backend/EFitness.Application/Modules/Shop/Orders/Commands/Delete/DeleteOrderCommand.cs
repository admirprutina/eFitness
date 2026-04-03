using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Shop.Orders.Commands.Delete
{
    public class DeleteOrderCommand : IRequest
    {
        public int Id { get; set; }
    }
}
