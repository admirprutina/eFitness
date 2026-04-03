using EFitness.API.Contracts.Notifications;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Notifications.Commands.Broadcast;
using EFitness.Application.Modules.Notifications.Commands.DeleteAll;
using EFitness.Application.Modules.Notifications.Commands.DeleteSelected;
using EFitness.Application.Modules.Notifications.Commands.MarkAllAsRead;
using EFitness.Application.Modules.Notifications.Commands.MarkAsRead;
using EFitness.Application.Modules.Notifications.Commands.RegisterDeviceToken;
using EFitness.Application.Modules.Notifications.Commands.SendToToken;
using EFitness.Application.Modules.Notifications.Queries.GetMyNotifications;
using EFitness.Application.Modules.Notifications.Queries.UnreadNotificationsCount;
using EFitness.Domain.Enums;
using System.Security.Claims;

namespace EFitness.API.Controllers
{
    [ApiController]
    [Route("api/notifications")]
    public class NotificationsController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly INotificationService _notificationService;

        public NotificationsController(
            ISender sender,
            INotificationService notificationService)
        {
            _sender = sender;
            _notificationService = notificationService;
        }

        [HttpGet("my")]
        [Authorize]
        public async Task<PageResult<GetMyNotificationsQueryDto>> GetMy([FromQuery] GetMyNotificationsQuery query, CancellationToken ct)
        {
            var result = await _sender.Send(query, ct);
            return result;
        }

        [Authorize]
        [HttpPatch("{id:int}/read")]
        public async Task<IActionResult> MarkAsRead(int id, CancellationToken ct)
        {
            await _sender.Send(new MarkNotificationAsReadCommand(id), ct);
            return NoContent();
        }

        [Authorize]
        [HttpPatch("read-all")]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
        {
            await _sender.Send(new MarkAllNotificationsAsReadCommand(), ct);
            return NoContent();
        }

        [Authorize]
        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount(CancellationToken ct)
        {
            var result = await _sender.Send(new UnreadNotificationsCountQuery(), ct);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("register-device-token")]
        public async Task<IActionResult> RegisterDeviceToken([FromBody] RegisterDeviceTokenRequest request, CancellationToken ct)
        {
            await _sender.Send(new RegisterDeviceTokenCommand(request.Token), ct);
            return NoContent();
        }

        [HttpPost("send-to-token")]
        [AllowAnonymous]
        public async Task<IActionResult> SendToToken([FromBody] SendToTokenRequest request, CancellationToken ct)
        {
            var command = new SendNotificationToTokenCommand(request.Token, request.Title, request.Body);
            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPost("broadcast")]
        [AllowAnonymous]
        public async Task<IActionResult> Broadcast([FromBody] BroadcastNotificationRequest request, CancellationToken ct)
        {
            var command = new BroadcastNotificationCommand(request.Title, request.Body);
            await _sender.Send(command, ct);
            return NoContent();
        }

        [HttpPost("test-create")]
        [Authorize]
        public async Task<IActionResult> TestCreate(CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            await _notificationService.CreateAsync(
                userId: userId,
                title: "Test notification",
                message: "Ovo je test notifikacija povezana sa bazom i push-om.",
                category: NotificationCategory.System,
                priority: NotificationPriority.Normal,
                actionUrl: null,
                ct: ct);

            return NoContent();
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> DeleteSelected([FromBody] DeleteSelectedNotificationsRequest request, CancellationToken ct)
        {
            await _sender.Send(new DeleteSelectedCommand(request.NotificationIds), ct);
            return NoContent();
        }

        [Authorize]
        [HttpDelete("all")]
        public async Task<IActionResult> DeleteAll(CancellationToken ct)
        {
            await _sender.Send(new DeleteAllCommand(), ct);
            return NoContent();
        }
    }
}