using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatConversations
{
    public class GetChatConversationsQueryDto
    {
        public int MemberId { get; set; }
        public int TrainerId { get; set; }

        public int PeerUserId { get; set; }
        public string PeerFullName { get; set; } = null!;
        public string PeerRole { get; set; } = null!;

        public string LastMessage { get; set; } = null!;
        public DateTime LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
    }
}


