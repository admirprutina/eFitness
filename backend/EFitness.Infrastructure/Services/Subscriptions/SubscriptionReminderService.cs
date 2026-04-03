using EFitness.Application.Abstractions;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Modules.Memberships.Subscriptions.Services;
using EFitness.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EFitness.Infrastructure.Services.Subscriptions
{
    public sealed class SubscriptionReminderService : ISubscriptionReminderService
    {
        private readonly IAppDbContext _ctx;
        private readonly IPushNotificationService _notificationService;
        private readonly ILogger<SubscriptionReminderService> _logger;

        public SubscriptionReminderService(IAppDbContext ctx, IPushNotificationService notificationService, ILogger<SubscriptionReminderService> logger)
        {
            _ctx = ctx;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task ProcessAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;

            var windowStart = now.AddHours(23);
            var windowEnd = now.AddHours(25);

            var expiringSubscriptions = await _ctx.Subscriptions
                .Include(s => s.Member)
                .Where(s =>
                    s.Reminder24hSentAt == null &&
                    s.EndDate >= windowStart &&
                    s.EndDate <= windowEnd &&
                    (s.Status == "active" || s.Status == "Active"))
                .ToListAsync(ct);

            if (expiringSubscriptions.Count == 0)
            {
                _logger.LogInformation("SubscriptionReminderService: no subscriptions in 24h window.");
                return;
            }

            var title = "Subscription reminder";

            foreach (var sub in expiringSubscriptions)
            {
                try
                {
                    var userId = sub.Member.UserId;

                    var tokens = await _ctx.UserDeviceTokens
                        .Where(t => t.UserId == userId)
                        .Select(t => t.Token)
                        .ToListAsync(ct);

                    if (tokens.Count == 0)
                    {
                        _logger.LogInformation( 
                            "SubscriptionReminderService: no device tokens for UserId={UserId}, SubscriptionId={SubscriptionId}. Will retry.",
                            userId,
                            sub.SubscriptionId);

                        continue; 
                    }

                    var hoursLeft = (sub.EndDate - now).TotalHours;
                    var body = $"Your subscription expires in about {Math.Round(hoursLeft)} hours.";

                    foreach (var token in tokens.Distinct())
                    {
                        await _notificationService.SendToTokenAsync(token, title, body, ct);
                    }

                    _ctx.Notifications.Add(new NotificationEntity
                    {
                        Title = title,
                        Message = body
                    });

                    sub.Reminder24hSentAt = now;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "SubscriptionReminderService: failed for SubscriptionId={SubscriptionId}.",
                        sub.SubscriptionId);
                }
            }

            await _ctx.SaveChangesAsync(ct);
        }
    }
}
