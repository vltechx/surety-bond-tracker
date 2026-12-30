using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Data;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Api.Data;

/// <summary>Fills an empty development database with made-up data. Dates are relative to today.</summary>
public static class DevelopmentDataSeeder
{
    private const int BondCount = 50;

    private static readonly string[] Obligees =
    [
        "City of Riverton", "Lakeside School District", "Granite County Highways",
        "Harbor Port Authority", "State Parks Department", "Northfield Water Utility"
    ];

    public static async Task SeedAsync(BondDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Principals.AnyAsync(cancellationToken))
        {
            return;
        }

        var principals = CreatePrincipals();
        db.Principals.AddRange(principals);
        db.Bonds.AddRange(CreateBonds(principals, DateOnly.FromDateTime(DateTime.UtcNow)));

        await db.SaveChangesAsync(cancellationToken);
    }

    private static List<Principal> CreatePrincipals() =>
    [
        new() { Name = "Summit Ridge Builders", State = "CO", ApprovedLimit = 5_000_000m },
        new() { Name = "Blue Heron Construction", State = "MA", ApprovedLimit = 2_500_000m },
        new() { Name = "Ironwood Contracting", State = "TX", ApprovedLimit = 10_000_000m },
        new() { Name = "Prairie Line Paving", State = "KS", ApprovedLimit = 1_000_000m },
        new() { Name = "Cedar Point Electric", State = "OH", ApprovedLimit = 750_000m },
        new() { Name = "Copper Canyon Mechanical", State = "AZ", ApprovedLimit = 1_500_000m },
        new() { Name = "Tidewater Bridge Works", State = "VA", ApprovedLimit = 8_000_000m },
        new() { Name = "Old Mill Roofing", State = "NY", ApprovedLimit = 500_000m }
    ];

    private static IEnumerable<Bond> CreateBonds(List<Principal> principals, DateOnly today)
    {
        // A fixed seed gives the same amounts every time, so results are comparable between runs.
        var random = new Random(2026);
        var types = Enum.GetValues<BondType>();

        for (var i = 0; i < BondCount; i++)
        {
            var principal = principals[i % principals.Count];
            var (status, daysUntilExpiry) = PickLifecycle(i, random);
            var expiryDate = today.AddDays(daysUntilExpiry);

            // 10-90% of the limit in whole thousands, so every bond respects the approved limit.
            var bondAmount = Math.Round(principal.ApprovedLimit * random.Next(10, 91) / 100m / 1000m) * 1000m;
            var premiumRate = random.Next(10, 26) / 1000m; // 1.0-2.5%

            yield return new Bond
            {
                BondNumber = $"SBT-{i + 1:D5}",
                Type = types[i % types.Length],
                Principal = principal,
                Obligee = Obligees[random.Next(Obligees.Length)],
                BondAmount = bondAmount,
                Premium = Math.Round(bondAmount * premiumRate, 2),
                EffectiveDate = expiryDate.AddYears(-1),
                ExpiryDate = expiryDate,
                Status = status
            };
        }
    }

    // The first group stays Active on purpose: the daily job should be what marks them Expiring.
    private static (BondStatus Status, int DaysUntilExpiry) PickLifecycle(int index, Random random) => index switch
    {
        < 8 => (BondStatus.Active, random.Next(1, 30)),
        < 16 => (BondStatus.Expired, -random.Next(10, 300)),
        < 20 => (BondStatus.Cancelled, random.Next(60, 330)),
        _ => (BondStatus.Active, random.Next(45, 330))
    };
}
