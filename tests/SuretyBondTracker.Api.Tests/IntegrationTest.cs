using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SuretyBondTracker.Api.Data;
using SuretyBondTracker.Api.Models;

namespace SuretyBondTracker.Api.Tests;

/// <summary>Shares one API and database between all test classes, and runs them one at a time.</summary>
[CollectionDefinition(Name)]
public class ApiCollection : ICollectionFixture<BondApiFactory>
{
    public const string Name = "Api";
}

/// <summary>Base class that gives each test an empty database and an HTTP client.</summary>
[Collection(ApiCollection.Name)]
public abstract class IntegrationTest(BondApiFactory factory) : IAsyncLifetime
{
    protected HttpClient Client { get; } = factory.CreateClient();

    public Task InitializeAsync() => WithDbAsync(async db =>
    {
        await db.Bonds.ExecuteDeleteAsync();
        await db.Principals.ExecuteDeleteAsync();
    });

    public Task DisposeAsync() => Task.CompletedTask;

    protected async Task WithDbAsync(Func<BondDbContext, Task> action)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<BondDbContext>());
    }

    protected async Task<Principal> AddPrincipalAsync(decimal approvedLimit = 1_000_000m)
    {
        var principal = new Principal { Name = "Test Builders", State = "MA", ApprovedLimit = approvedLimit };
        await WithDbAsync(async db =>
        {
            db.Principals.Add(principal);
            await db.SaveChangesAsync();
        });
        return principal;
    }
}
