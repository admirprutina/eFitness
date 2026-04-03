using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.Orders.Queries.GetById
{
    public class GetOrderByIdQueryDto
    {
        public int OrderId { get; init; }
        public int MemberId { get; init; }
        public DateTime OrderedAt { get; init; }
        public string Status { get; init; } = null!;
        public decimal TotalPrice { get; init; }

        public IReadOnlyList<OrderItemDto> Items { get; init; } = Array.Empty<OrderItemDto>();
    }

    public class OrderItemDto
    {
        public int OrderItemId { get; init; }
        public int ProductId { get; init; }
        public string ProductName { get; init; } = null!;
        public int Quantity { get; init; }
        public decimal Price { get; init; }
    }
}
