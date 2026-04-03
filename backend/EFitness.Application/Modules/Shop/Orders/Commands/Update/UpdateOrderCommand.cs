using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Shop.Orders.Commands.Update
{
    public class UpdateOrderCommand : IRequest
    {
        public int Id { get; set; }

        public string? Status { get; set; }
        public DateTime? OrderedAt { get; set; }
    }
}
