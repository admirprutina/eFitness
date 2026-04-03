using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatConversations
{
    public class GetChatConversationsQuery : IRequest<IReadOnlyList<GetChatConversationsQueryDto>>
    {
        public GetChatConversationsQuery()
        {
        }
    }
}
