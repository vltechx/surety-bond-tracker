using System.Net.Http.Json;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Tests;

public class PrincipalsTests(BondApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task GetAll_ReturnsPrincipalsSortedByName()
    {
        await WithDbAsync(async db =>
        {
            db.Principals.AddRange(
                new Principal { Name = "Zenith Paving", State = "MA", ApprovedLimit = 750_000m },
                new Principal { Name = "Acme Builders", State = "OH", ApprovedLimit = 2_000_000m });
            await db.SaveChangesAsync();
        });

        var principals = await Client.GetFromJsonAsync<List<PrincipalResponse>>("/api/principals") ?? [];

        Assert.Equal(
            [("Acme Builders", 2_000_000m), ("Zenith Paving", 750_000m)],
            principals.Select(p => (p.Name, p.ApprovedLimit)));
    }
}
