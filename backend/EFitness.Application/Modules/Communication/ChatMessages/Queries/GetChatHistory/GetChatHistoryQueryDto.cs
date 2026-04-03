using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetHistory
{
    public class GetChatHistoryQueryDto
    {
        public int MessageId { get; set; }

        public int MemberId { get; set; }
        public int TrainerId { get; set; }

        public string Content { get; set; } = null!;
        public DateTime SentAt { get; set; }
        
        public bool IsFromMember { get; set; }
        public bool IsRead { get; set; }
    }
}

