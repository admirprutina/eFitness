using EFitness.Application.Abstractions;
using EFitness.Application.Abstractions.Security;
using EFitness.Domain.Entities;
using EFitness.Infrastructure.Common;
using EFitness.Infrastructure.Common.Options;
using EFitness.Infrastructure.Database;
using EFitness.Infrastructure.Security;
using EFitness.Shared.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using EFitness.Application.Common.Interfaces;
using EFitness.Infrastructure.Services.Email;
using EFitness.Infrastructure.Services.Notifications;
using EFitness.Application.Modules.Memberships.Subscriptions.Services;
using EFitness.Infrastructure.Services.Subscriptions;

namespace EFitness.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment env)
    {
        services.AddDbContext<DatabaseContext>((sp, options) =>
        {
            if (env.IsEnvironment("Test"))
            {
                options.UseInMemoryDatabase("IntegrationTestsDb");
                return;
            }

            
            var connectionString = configuration.GetConnectionString("Default")
                                   ?? throw new InvalidOperationException(
                                       "Connection string 'Default' is not configured.");

            options.UseSqlServer(connectionString);
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<DatabaseContext>());

        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddScoped<IPasswordHasher<UserEntity>, PasswordHasher<UserEntity>>();
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.Configure<RecaptchaOptions>(configuration.GetSection(RecaptchaOptions.SectionName));
        services.AddHttpClient<IRecaptchaValidator, RecaptchaValidator>();
        services.AddSingleton<IRateLimiter, InMemoryRateLimiter>();
        services.AddScoped<IPushNotificationService, PushNotificationService>();
        services.AddScoped<ISubscriptionReminderService, SubscriptionReminderService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
        services.AddScoped<IEmailService, SmtpEmailService>();

        return services;
    }
}
