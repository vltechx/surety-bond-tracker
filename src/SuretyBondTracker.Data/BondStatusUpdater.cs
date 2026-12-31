using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Data.Models;

namespace SuretyBondTracker.Data;

/// <summary>Moves bonds to Expired or Expiring based on their expiry date. Safe to run more than once.</summary>
public class BondStatusUpdater(BondDbContext db)
{
    public async Task<(int Expired, int Expiring)> UpdateAsync(DateOnly today, CancellationToken cancellationToken)
    {
        // Past-due bonds first, so the second update only sees bonds that are still in force.
        var expired = await db.Bonds
            .Where(b => b.Status == BondStatus.Active || b.Status == BondStatus.Expiring)
            .Where(b => b.ExpiryDate < today)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.Status, BondStatus.Expired), cancellationToken);

        var cutoff = today.AddDays(Bond.ExpiringWindowDays);
        var expiring = await db.Bonds
            .Where(b => b.Status == BondStatus.Active && b.ExpiryDate <= cutoff)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.Status, BondStatus.Expiring), cancellationToken);

        return (expired, expiring);
    }
}
