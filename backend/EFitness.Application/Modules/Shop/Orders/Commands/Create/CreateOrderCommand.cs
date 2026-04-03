using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Shop.Orders.Commands.Create
{
    public class CreateOrderCommand : IRequest<int>
    {
        public int MemberId { get; set; }

        public string? Status { get; set; }
        public DateTime? OrderedAt { get; set; }

        public List<CreateOrderItemDto> Items { get; set; } = new();
    }

    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
