using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFitness.Application.Modules.Memberships.Subscriptions.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EFitness.Infrastructure.BackgroundJobs
{
    public sealed class SubscriptionReminderHostedService : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SubscriptionReminderHostedService> _logger;

        public SubscriptionReminderHostedService(IServiceScopeFactory scopeFactory, ILogger<SubscriptionReminderHostedService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("SubscriptionReminderHostedService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var reminderService = scope.ServiceProvider
                        .GetRequiredService<ISubscriptionReminderService>(); 

                    await reminderService.ProcessAsync(stoppingToken);

                    _logger.LogInformation("Subscription reminder tick executed.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while executing subscription reminder tick.");
                }

                await Task.Delay(Interval, stoppingToken);
            }

            _logger.LogInformation("SubscriptionReminderHostedService stopped.");
        }
    }
}
