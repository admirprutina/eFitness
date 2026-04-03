using EFitness.Application.Abstractions;
using EFitness.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace EFitness.Infrastructure.Database.Seeders
{
    public static class AppDbContextSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var ctx = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserEntity>>();

            await DynamicDataSeeder.SeedAsync(ctx, hasher);
        }
    }
}