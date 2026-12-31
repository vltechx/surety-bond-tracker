using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Data;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Tests;

public class BondStatusUpdaterTests(BondApiFactory factory) : IntegrationTest(factory)
{
    private static readonly DateOnly Today = new(2027, 6, 15);

    [Theory]
    [InlineData(BondStatus.Active, 31, BondStatus.Active)]
    [InlineData(BondStatus.Active, 30, BondStatus.Expiring)]
    [InlineData(BondStatus.Active, 0, BondStatus.Expiring)]
    [InlineData(BondStatus.Active, -1, BondStatus.Expired)]
    [InlineData(BondStatus.Expiring, -1, BondStatus.Expired)]
    [InlineData(BondStatus.Cancelled, 10, BondStatus.Cancelled)]
    [InlineData(BondStatus.Cancelled, -1, BondStatus.Cancelled)]
    public async Task Update_SetsStatusFromExpiryDate(BondStatus before, int expiresInDays, BondStatus expected)
    {
        await AddBondAsync(before, expiresInDays);

        await WithDbAsync(db => new BondStatusUpdater(db).UpdateAsync(Today, CancellationToken.None));

        await WithDbAsync(async db => Assert.Equal(expected, (await db.Bonds.SingleAsync()).Status));
    }

    [Fact]
    public async Task Update_RunTwice_ChangesNothingTheSecondTime()
    {
        await AddBondAsync(BondStatus.Active, expiresInDays: 10);

        await WithDbAsync(async db =>
        {
            var updater = new BondStatusUpdater(db);
            Assert.Equal((0, 1), await updater.UpdateAsync(Today, CancellationToken.None));
            Assert.Equal((0, 0), await updater.UpdateAsync(Today, CancellationToken.None));
        });
    }

    private async Task AddBondAsync(BondStatus status, int expiresInDays)
    {
        var principal = await AddPrincipalAsync();
        await WithDbAsync(async db =>
        {
            db.Bonds.Add(new Bond
            {
                BondNumber = "TEST-1",
                Status = status,
                PrincipalId = principal.Id,
                Obligee = "City of Riverton",
                BondAmount = 10_000m,
                EffectiveDate = Today.AddDays(expiresInDays).AddYears(-1),
                ExpiryDate = Today.AddDays(expiresInDays)
            });
            await db.SaveChangesAsync();
        });
    }
}
