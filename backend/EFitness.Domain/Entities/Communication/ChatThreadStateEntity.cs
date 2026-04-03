using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities.Communication
{
    public class ChatThreadStateEntity
    {
        [Key]
        public int StateId { get; set; }

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public int TrainerId { get; set; }
        public TrainerEntity Trainer { get; set; } = null!;

        public DateTime? MemberClearedAt { get; set; }
        public DateTime? TrainerClearedAt { get; set; }
    }
}
