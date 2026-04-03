using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Communication.ChatMessages.Commands.ClearChatConversation
{
    public sealed record ClearChatConversationCommand(int MemberId, int TrainerId) : IRequest<Unit>;
}
