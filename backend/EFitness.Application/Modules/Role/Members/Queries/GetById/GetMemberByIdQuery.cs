using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Queries.GetById
{
    public class GetMemberByIdQuery : IRequest<GetMemberByIdQueryDto>
    {
        public int Id { get; set; }
    }
}
