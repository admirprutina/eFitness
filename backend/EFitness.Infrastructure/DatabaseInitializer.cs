using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace EFitness.Infrastructure.Database;

public static class DatabaseInitializer
{
    /// <summary>
    /// Centralized migration – for now only runs migrations, no seeding.
    /// </summary>
    public static async Task InitializeDatabaseAsync(
        this IServiceProvider services,
        IHostEnvironment env)
    {
        await using var scope = services.CreateAsyncScope();
        var ctx = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        // Za sada samo migracija baze, bez seed podataka
        await ctx.Database.MigrateAsync();
    }
}