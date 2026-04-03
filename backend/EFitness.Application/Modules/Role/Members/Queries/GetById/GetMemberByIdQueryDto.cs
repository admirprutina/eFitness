using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Role.Members.Queries.GetById
{
    public class GetMemberByIdQueryDto
    {
        public required int Id { get; init; }
        public DateTime JoinedAt { get; set; }
        public string FitnessLevel { get; set; } = null!;
        public string TrainingGoal { get; set; } = null!;

        public int? UserId { get; set; }
    }
}
