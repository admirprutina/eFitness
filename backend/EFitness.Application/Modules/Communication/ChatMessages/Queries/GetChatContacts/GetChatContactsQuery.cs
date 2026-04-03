using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatContacts
{
    public class GetChatContactsQuery : IRequest<IReadOnlyList<GetChatContactsQueryDto>>
    {
        public int CurrentUserId { get; }
        public string Role { get; }

        public GetChatContactsQuery(int currentUserId, string role)
        {
            CurrentUserId = currentUserId;
            Role = role;
        }
    }
}
