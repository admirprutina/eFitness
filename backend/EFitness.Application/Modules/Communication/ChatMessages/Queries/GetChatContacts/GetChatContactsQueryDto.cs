using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatContacts
{
    public class GetChatContactsQueryDto
    {
        public int MemberId { get; set; }
        public int TrainerId { get; set; }

        public int PeerUserId { get; set; }
        public string PeerFullName { get; set; } = null!;
        public string PeerRole { get; set; } = null!;
    }
}

