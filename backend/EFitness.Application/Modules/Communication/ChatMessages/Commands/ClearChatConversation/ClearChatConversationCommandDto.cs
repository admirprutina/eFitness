using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Communication.ChatMessages.Commands.ClearChatConversation
{
    public sealed class ClearChatConversationCommandDto
    {
        public int MemberId { get; set; }
        public int TrainerId { get; set; }
    }
}
