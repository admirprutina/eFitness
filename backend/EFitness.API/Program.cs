using EFitness.API;
using EFitness.API.Common;
using EFitness.API.Hubs;
using EFitness.API.Middleware;
using EFitness.Application.Common.Behaviors;
using EFitness.Application.Common.Interfaces;
using EFitness.Application.Common.Security;
using EFitness.Application.Configuration;
using EFitness.Application.Modules.Memberships.Subscriptions.Services;
using EFitness.Application.Modules.Notifications.Commands.SendToToken;
using EFitness.Infrastructure;
using EFitness.Infrastructure.BackgroundJobs;
using EFitness.Infrastructure.Database;
using EFitness.Infrastructure.Database.Seeders;
using EFitness.Infrastructure.Pdf;
using EFitness.Infrastructure.Services.Storage;
using FirebaseAdmin;
using Microsoft.Extensions.FileProviders;
using FluentValidation;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using QuestPDF.Infrastructure;
using Serilog;
using Stripe;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            Log.Information("Starting EFitness API.");

            var builder = WebApplication.CreateBuilder(args);

            var firebaseProjectId = builder.Configuration["Firebase:ProjectId"];
            var firebaseCredentialPath = builder.Configuration["Firebase:CredentialFilePath"];

            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile(firebaseCredentialPath),
                ProjectId = firebaseProjectId
            });

            builder.Services.Configure<RateLimitingOptions>(builder.Configuration.GetSection("RateLimiting"));

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials());
            });

            builder.Host.UseSerilog((ctx, services, cfg) =>
            {
                cfg.ReadFrom.Configuration(ctx.Configuration)
                   .ReadFrom.Services(services)
                   .Enrich.FromLogContext()
                   .Enrich.WithThreadId()
                   .Enrich.WithProcessId()
                   .Enrich.WithMachineName();
            });

            builder.Logging.ClearProviders();

            builder.Services
                .AddAPI(builder.Configuration, builder.Environment)
                .AddInfrastructure(builder.Configuration, builder.Environment)
                .AddApplication();

            builder.Services.PostConfigureAll<JwtBearerOptions>(options =>
            {
                var prev = options.Events?.OnMessageReceived;

                options.Events ??= new JwtBearerEvents();

                options.Events.OnMessageReceived = async context =>
                {
                    if (prev is not null)
                        await prev(context);

                    var accessToken = context.Request.Query["access_token"];
                    var path = context.HttpContext.Request.Path;

                    if (!string.IsNullOrEmpty(accessToken) &&
                        path.StartsWithSegments("/hubs/chat"))
                    {
                        context.Token = accessToken;
                    }
                };
            });

            builder.Services.AddSignalR();
            builder.Services.AddValidatorsFromAssembly(typeof(SendNotificationToTokenCommandValidator).Assembly);
            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            builder.Services.AddTransient<ExceptionHandlingMiddleware>();
            builder.Services.AddScoped<IProductImageStorage, ProductImageStorage>();
            builder.Services.AddScoped<IOrderInvoiceGenerator, OrderInvoiceGenerator>();
            builder.Services.AddScoped<IMonthlyReportGenerator, MonthlyReportGenerator>();
            builder.Services.AddHostedService<SubscriptionReminderHostedService>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

            var stripeSettings = new StripeSettings();
            builder.Configuration.GetSection("Stripe").Bind(stripeSettings);

            if (string.IsNullOrEmpty(stripeSettings.SecretKey))
            {
                throw new InvalidOperationException("Stripe SecretKey is not configured. Please add it to appsettings.json");
            }

            StripeConfiguration.ApiKey = stripeSettings.SecretKey;

            builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
            builder.Services.AddScoped<IStripeCheckoutService, StripeCheckoutService>();
            builder.Services.AddScoped<IStripeWebhookService, StripeWebhookService>();
            builder.Services.AddScoped<IStripeCustomerService, StripeCustomerService>();

            var app = builder.Build();

            app.UseCors("AllowAngular");

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(uploadsPath),
                RequestPath = "/uploads"
            });

            app.UseStaticFiles();

            app.UseMiddleware<RateLimitingMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapHub<ChatHub>("/hubs/chat");
            app.MapControllers();

            await app.Services.InitializeDatabaseAsync(app.Environment);
            await AppDbContextSeeder.SeedAsync(app.Services);

            Log.Information("EFitness API started successfully.");
            await app.RunAsync();
        }
        catch (HostAbortedException)
        {
            Log.Information("Host aborted by EF Core tooling (design-time) - its ok.");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "EFitness API terminated unexpectedly.");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}