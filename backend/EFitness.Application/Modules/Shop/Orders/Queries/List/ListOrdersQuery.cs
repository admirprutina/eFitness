using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Common;

namespace EFitness.Application.Modules.Shop.Orders.Queries.List
{
    public sealed class ListOrdersQuery : BasePagedQuery<ListOrdersQueryDto>
    {
        public int? MemberId { get; init; }
        public string? Status { get; init; }
    }
}
