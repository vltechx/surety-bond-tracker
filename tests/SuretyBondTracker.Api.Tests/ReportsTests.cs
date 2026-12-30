using System.Net.Http.Json;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Tests;

public class ReportsTests(BondApiFactory factory) : IntegrationTest(factory)
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task BondSummary_TotalsByType_LeavesOutCancelledBonds()
    {
        await AddBondsAsync(
            NewBond("BID-1", BondType.Bid, BondStatus.Active, premium: 100.25m),
            NewBond("BID-2", BondType.Bid, BondStatus.Expired, premium: 200.50m),
            NewBond("BID-3", BondType.Bid, BondStatus.Cancelled, premium: 999m),
            NewBond("PAY-1", BondType.Payment, BondStatus.Expiring, premium: 50m));

        var summary = await Client.GetFromJsonAsync<List<BondTypeSummary>>("/api/reports/bond-summary");

        Assert.Equal(
            [new BondTypeSummary("Bid", 2, 300.75m), new BondTypeSummary("Payment", 1, 50m)],
            summary!);
    }

    [Fact]
    public async Task ExpiringBonds_ReturnsOpenBondsInTheNext30Days_SoonestFirst()
    {
        await AddBondsAsync(
            NewBond("DAY-30", status: BondStatus.Active, expiresInDays: 30),
            NewBond("TODAY", status: BondStatus.Expiring, expiresInDays: 0),
            NewBond("DAY-31", status: BondStatus.Active, expiresInDays: 31),
            NewBond("YESTERDAY", status: BondStatus.Active, expiresInDays: -1),
            NewBond("CANCELLED", status: BondStatus.Cancelled, expiresInDays: 10));

        var bonds = await Client.GetFromJsonAsync<List<BondResponse>>("/api/reports/expiring-bonds");

        Assert.Equal(["TODAY", "DAY-30"], bonds!.Select(b => b.BondNumber));
    }

    private async Task AddBondsAsync(params Bond[] bonds)
    {
        var principal = await AddPrincipalAsync();
        foreach (var bond in bonds)
        {
            bond.PrincipalId = principal.Id;
        }

        await WithDbAsync(async db =>
        {
            db.Bonds.AddRange(bonds);
            await db.SaveChangesAsync();
        });
    }

    private static Bond NewBond(
        string number,
        BondType type = BondType.Bid,
        BondStatus status = BondStatus.Active,
        decimal premium = 100m,
        int expiresInDays = 100) => new()
    {
        BondNumber = number,
        Type = type,
        Status = status,
        Obligee = "City of Riverton",
        BondAmount = 10_000m,
        Premium = premium,
        EffectiveDate = Today.AddDays(expiresInDays).AddYears(-1),
        ExpiryDate = Today.AddDays(expiresInDays)
    };
}
