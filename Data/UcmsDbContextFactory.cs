using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Assignment_3.Data;

// Used by `dotnet ef` so it can create the DbContext without running Program.cs.
public sealed class UcmsDbContextFactory : IDesignTimeDbContextFactory<UcmsDbContext>
{
    public UcmsDbContext CreateDbContext(string[] args)
    {
        // Design-time: read appsettings.json if present, otherwise fall back to the default.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Data Source=ucms_migrations.db";

        var optionsBuilder = new DbContextOptionsBuilder<UcmsDbContext>();
        optionsBuilder.UseSqlite(connectionString);

        return new UcmsDbContext(optionsBuilder.Options);
    }
}

