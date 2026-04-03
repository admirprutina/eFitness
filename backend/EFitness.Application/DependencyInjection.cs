using EFitness.Application.Modules.Communication.Feedbacks.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace EFitness.Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(assembly));

        services.AddScoped<IFeedbackValidationService, FeedbackValidationService>();

        return services;
    }
}