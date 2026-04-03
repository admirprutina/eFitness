using System.Threading;
using System.Threading.Tasks;
using EFitness.Application.Common.Interfaces;
using MediatR;

namespace EFitness.Application.Modules.Notifications.Commands.SendToToken
{
    public sealed class SendNotificationToTokenCommandHandler : IRequestHandler<SendNotificationToTokenCommand>
    {
        private readonly IPushNotificationService _notificationService;

        public SendNotificationToTokenCommandHandler(IPushNotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task Handle(SendNotificationToTokenCommand request, CancellationToken ct)
        {
            await _notificationService.SendToTokenAsync(request.Token, request.Title, request.Body, ct);
        }
    }
}
