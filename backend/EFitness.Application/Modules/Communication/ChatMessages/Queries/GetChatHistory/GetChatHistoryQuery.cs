using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Communication.ChatMessages.Queries.GetHistory
{
    public class GetChatHistoryQuery : IRequest<IReadOnlyList<GetChatHistoryQueryDto>>
    {
        public int MemberId { get; }
        public int TrainerId { get; }

        public GetChatHistoryQuery(int memberId, int trainerId)
        {
            MemberId = memberId;
            TrainerId = trainerId;
        }
    }
}

