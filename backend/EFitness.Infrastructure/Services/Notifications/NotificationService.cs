using EFitness.Application.Common.Interfaces;
using EFitness.Domain.Entities;
using EFitness.Domain.Enums;
using EFitness.Infrastructure.Database;
using Microsoft.Extensions.Logging;

namespace EFitness.Infrastructure.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly DatabaseContext _dbContext;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            DatabaseContext dbContext,
            IPushNotificationService pushNotificationService,
            ILogger<NotificationService> logger)
        {
            _dbContext = dbContext;
            _pushNotificationService = pushNotificationService;
            _logger = logger;
        }

        public async Task CreateAsync(
            int userId,
            string title,
            string message,
            NotificationCategory category,
            NotificationPriority priority,
            string? actionUrl = null,
            CancellationToken ct = default)
        {
            var notification = new NotificationEntity
            {
                UserId = userId,
                Title = title,
                Message = message,
                SentAt = DateTime.UtcNow,
                Status = "Sent",
                IsRead = false,
                Category = category,
                Priority = priority,
                ActionUrl = actionUrl
            };

            _dbContext.Notifications.Add(notification);
            await _dbContext.SaveChangesAsync(ct);

            var tokens = await _dbContext.UserDeviceTokens
                .Where(x => x.UserId == userId)
                .Select(x => x.Token)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToListAsync(ct);

            foreach (var token in tokens)
            {
                try
                {
                    await _pushNotificationService.SendToTokenAsync(token, title, message, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Failed to send push notification to user {UserId} for token {Token}.",
                        userId,
                        token);
                }
            }
        }
    }
}