using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace EFitness.Application.Modules.Communication.ChatMessages.Commands.MarkChatAsRead
{
    public sealed record MarkChatAsReadCommand(int MemberId, int TrainerId) : IRequest<Unit>;
}
