using EFitness.Application.Modules.Communication.ChatMessages.Commands.ClearChatConversation;
using EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatContacts;
using EFitness.Application.Modules.Communication.ChatMessages.Queries.GetChatConversations;
using EFitness.Application.Modules.Communication.ChatMessages.Queries.GetHistory;
using EFitness.Application.Modules.Communication.ChatMessages.Commands.MarkChatAsRead;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace EFitness.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class ChatMessagesController : ControllerBase
    {
        private readonly ISender _sender;

        public ChatMessagesController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("history")]
        public async Task<IReadOnlyList<GetChatHistoryQueryDto>> GetHistory([FromQuery] int memberId, [FromQuery] int trainerId, CancellationToken ct)
        {
            var query = new GetChatHistoryQuery(memberId, trainerId);
            var result = await _sender.Send(query, ct);
            return result;
        }

        [HttpGet("conversations")]
        public async Task<IReadOnlyList<GetChatConversationsQueryDto>> GetConversations(CancellationToken ct)
        {
            var query = new GetChatConversationsQuery();
            var result = await _sender.Send(query, ct);
            return result;
        }

        [HttpGet("contacts")]
        public async Task<IReadOnlyList<GetChatContactsQueryDto>> GetContacts(CancellationToken ct)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdStr) || !int.TryParse(userIdStr, out var userId))
                throw new InvalidOperationException("User id is missing in token.");

            var role = User.FindFirstValue(ClaimTypes.Role);
            if (string.IsNullOrWhiteSpace(role))
                throw new InvalidOperationException("User role is missing in token.");

            var query = new GetChatContactsQuery(userId, role);
            return await _sender.Send(query, ct);
        }

        [HttpPost("clear")]
        public async Task<IActionResult> Clear([FromBody] ClearChatConversationCommandDto dto, CancellationToken ct)
        {
            var command = new ClearChatConversationCommand(dto.MemberId, dto.TrainerId);

            await _sender.Send(command, ct);

            return NoContent();
        }

        [HttpPost("mark-as-read")]
        public async Task<IActionResult> MarkAsRead([FromBody] ClearChatConversationCommandDto dto, CancellationToken ct)
        {
            await _sender.Send(
                new MarkChatAsReadCommand(dto.MemberId, dto.TrainerId),
                ct);

            return NoContent();
        }
    }
}
