using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Commands.Delete
{
    public class DeleteMemberCommand: IRequest<Unit>
    {
        public required int Id { get; set; }
    }
}
