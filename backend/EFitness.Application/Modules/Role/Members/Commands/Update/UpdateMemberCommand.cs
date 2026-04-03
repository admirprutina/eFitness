using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Commands.Update
{
    public class UpdateMemberCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public int Id { get; set; }

        public DateTime JoinedAt { get; set; }
        public string FitnessLevel { get; set; } = null!;
        public string TrainingGoal { get; set; } = null!;
    }
}
