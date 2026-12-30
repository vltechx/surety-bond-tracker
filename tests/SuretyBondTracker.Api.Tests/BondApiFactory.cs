using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SuretyBondTracker.Api.Data;

namespace SuretyBondTracker.Api.Tests;

/// <summary>Runs the API in memory against its own SQL Server database, recreated for each test run.</summary>
public class BondApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // This database is deleted on every run. Keep the name different from the development database.
    private const string TestDatabase = "SuretyBondTracker_Tests";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Not "Development", so the sample data seeder doesn't run.
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:BondDb", GetTestConnectionString());
    }

    public async Task InitializeAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<BondDbContext>();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    Task IAsyncLifetime.DisposeAsync() => DisposeAsync().AsTask();

    // Same server and login as development: user-secrets locally, an environment variable in CI.
    private static string GetTestConnectionString()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .AddEnvironmentVariables()
            .Build();
        var connectionString = configuration.GetConnectionString("BondDb")
            ?? throw new InvalidOperationException("Set the connection string 'BondDb' in user-secrets.");

        return new SqlConnectionStringBuilder(connectionString) { InitialCatalog = TestDatabase }.ConnectionString;
    }
}
