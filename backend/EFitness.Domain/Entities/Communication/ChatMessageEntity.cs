using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Domain.Entities
{
    public class ChatMessageEntity
    {
        [Key]
        public int MessageId { get; set; }

        public int MemberId { get; set; }
        public MemberEntity Member { get; set; } = null!;

        public int TrainerId { get; set; }
        public TrainerEntity Trainer { get; set; } = null!;

        [Required]
        [MaxLength(1000)]
        public string Content { get; set; } = null!;      
        public DateTime SentAt { get; set; }

        public bool IsFromMember { get; set; }
        public bool IsRead { get; set; }
    }
}
