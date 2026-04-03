using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Shop.Orders.Queries.List
{
    public sealed class ListOrdersQueryDto
    {
        public int OrderId { get; init; }
        public int MemberId { get; init; }
        public DateTime OrderedAt { get; init; }
        public string Status { get; init; } = null!;
        public decimal TotalPrice { get; init; }
    }
}
