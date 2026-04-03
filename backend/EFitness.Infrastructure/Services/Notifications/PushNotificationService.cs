using System.Collections.Generic;
using EFitness.Application.Common.Interfaces;
using FirebaseAdmin.Messaging;
using Microsoft.Extensions.Logging;

namespace EFitness.Infrastructure.Services.Notifications
{
    public class PushNotificationService : IPushNotificationService
    {
        private const string BroadcastTopic = "all-users";

        private readonly ILogger<PushNotificationService> _logger;

        public PushNotificationService(ILogger<PushNotificationService> logger)
        {
            _logger = logger;
        }

        public async Task SendToTokenAsync(string token, string title, string body, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("Skipping notification send because token is null or empty.");
                return;
            }

            var message = new Message
            {
                Token = token,
                Data = new Dictionary<string, string>
    {
        { "title", title },
        { "body", body },
        { "type", "custom-notification" }
    }
            };

            try
            {
                var response = await FirebaseMessaging.DefaultInstance.SendAsync(message, ct);

                _logger.LogInformation(
                    "Firebase notification sent. Token: {Token}, Response: {Response}",
                    token,
                    response);
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogError(ex, "Error sending Firebase notification. Token: {Token}", token);
            }
        }

        public async Task BroadcastAsync(string title, string body, CancellationToken ct = default)
        {
            var message = new Message
            {
                Topic = BroadcastTopic,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },
                Data = new Dictionary<string, string>
                {
                    { "title", title },
                    { "body", body },
                    { "type", "broadcast" }
                }
            };

            try
            {
                var response = await FirebaseMessaging.DefaultInstance.SendAsync(message, ct);

                _logger.LogInformation(
                    "Firebase broadcast notification sent. Topic: {Topic}, Response: {Response}",
                    BroadcastTopic,
                    response);
            }
            catch (FirebaseMessagingException ex)
            {
                _logger.LogError(ex, "Error sending Firebase broadcast notification. Topic: {Topic}", BroadcastTopic);
            }
        }
    }
}