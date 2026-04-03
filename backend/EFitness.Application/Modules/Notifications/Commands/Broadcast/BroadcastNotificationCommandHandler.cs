using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Common.Interfaces;
using MediatR;

namespace EFitness.Application.Modules.Notifications.Commands.Broadcast
{
    internal sealed class BroadcastNotificationCommandHandler : IRequestHandler<BroadcastNotificationCommand>
    {
        private readonly IPushNotificationService _notificationService;

        public BroadcastNotificationCommandHandler(IPushNotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task Handle(BroadcastNotificationCommand request, CancellationToken ct)
        {
            await _notificationService.BroadcastAsync(request.Title, request.Body, ct);
        }
    }
}
