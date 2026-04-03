using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Queries.List
{
    public class ListMembersQuery : BasePagedQuery<ListMembersQueryDto>
    {
        public string? Search {  get; set; }
    }
}
