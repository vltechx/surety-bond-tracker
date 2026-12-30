using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Tests;

public class BondsTests(BondApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Create_ValidBond_ReturnsCreatedBondThatCanBeFetched()
    {
        var principal = await AddPrincipalAsync();

        var response = await Client.PostAsJsonAsync("/api/bonds", NewBond(principal.Id));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<BondResponse>();
        Assert.NotNull(created);
        Assert.Equal(BondStatus.Active, created.Status);
        Assert.Equal(principal.Name, created.PrincipalName);

        var fetched = await Client.GetFromJsonAsync<BondResponse>(response.Headers.Location);
        Assert.Equal(created, fetched);
    }

    [Fact]
    public async Task Create_AmountExactlyAtLimit_IsAllowed()
    {
        var principal = await AddPrincipalAsync(approvedLimit: 500_000m);

        var response = await Client.PostAsJsonAsync("/api/bonds", NewBond(principal.Id) with { BondAmount = 500_000m });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_AmountOverLimit_ReturnsBadRequestAndSavesNothing()
    {
        var principal = await AddPrincipalAsync(approvedLimit: 500_000m);

        var response = await Client.PostAsJsonAsync("/api/bonds", NewBond(principal.Id) with { BondAmount = 500_000.01m });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("exceeds the approved limit of 500,000.00", problem?.Detail);
        Assert.Empty(await GetAllBondsAsync());
    }

    [Fact]
    public async Task Create_UnknownPrincipal_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync("/api/bonds", NewBond(principalId: 0));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Principal 0 does not exist.", problem?.Detail);
    }

    [Fact]
    public async Task Create_DuplicateBondNumber_ReturnsConflict()
    {
        var principal = await AddPrincipalAsync();
        var bond = NewBond(principal.Id);
        (await Client.PostAsJsonAsync("/api/bonds", bond)).EnsureSuccessStatusCode();

        var response = await Client.PostAsJsonAsync("/api/bonds", bond);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Single(await GetAllBondsAsync());
    }

    [Fact]
    public async Task Create_ExpiryBeforeEffectiveDate_ReturnsBadRequest()
    {
        var principal = await AddPrincipalAsync();
        var bond = NewBond(principal.Id);

        var response = await Client.PostAsJsonAsync(
            "/api/bonds", bond with { ExpiryDate = bond.EffectiveDate.AddDays(-1) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("ExpiryDate", problem!.Errors.Keys);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        var response = await Client.GetAsync("/api/bonds/0");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<List<BondResponse>> GetAllBondsAsync() =>
        await Client.GetFromJsonAsync<List<BondResponse>>("/api/bonds") ?? [];

    private static CreateBondRequest NewBond(int principalId) => new()
    {
        BondNumber = "TEST-1",
        Type = BondType.Performance,
        PrincipalId = principalId,
        Obligee = "City of Riverton",
        BondAmount = 100_000m,
        Premium = 1_500m,
        EffectiveDate = new DateOnly(2027, 1, 1),
        ExpiryDate = new DateOnly(2028, 1, 1)
    };
}
