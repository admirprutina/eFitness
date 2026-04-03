using EFitness.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EFitness.Infrastructure.Database;

public class DatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        // 1) Učitaj konfiguraciju (appsettings.json) iz EFitness.API projekta
        var basePath = Directory.GetCurrentDirectory();

        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables();

        var configuration = builder.Build();

        var connString = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(connString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        // 2) Konfiguriši DbContextOptions za DatabaseContext
        var optionsBuilder = new DbContextOptionsBuilder<DatabaseContext>();
        optionsBuilder.UseSqlServer(connString);

        // 3) TimeProvider za design-time (može sistemski)
        var clock = TimeProvider.System;

        return new DatabaseContext(optionsBuilder.Options, clock);
    }
}
