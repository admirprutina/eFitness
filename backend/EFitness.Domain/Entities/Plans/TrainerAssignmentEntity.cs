using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class TrainerAssignmentEntity
    {
        [Key]
        public int AssignmentId { get; set; }

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public int TrainerId { get; set; }
        public TrainerEntity Trainer { get; set; } = null!;

        public DateTime AssignedAt { get; set; }          
        public string Status { get; set; } = null!;       
    }
}
