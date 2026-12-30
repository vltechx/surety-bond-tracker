using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Api.Data;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Api.Models;

namespace SuretyBondTracker.Api.Services;

public class ReportService(BondDbContext db)
{
    private const int ExpiringWindowDays = 30;

    public async Task<IReadOnlyList<BondTypeSummary>> GetSummaryByTypeAsync(CancellationToken cancellationToken) =>
        await db.Database
            .SqlQuery<BondTypeSummary>($"EXEC dbo.usp_BondSummaryByType")
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BondResponse>> GetExpiringAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var cutoff = today.AddDays(ExpiringWindowDays);

        return await db.Bonds
            .Where(b => b.Status == BondStatus.Active || b.Status == BondStatus.Expiring)
            .Where(b => b.ExpiryDate >= today && b.ExpiryDate <= cutoff)
            .OrderBy(b => b.ExpiryDate)
            .ThenBy(b => b.Id)
            .Select(BondProjections.ToResponse)
            .ToListAsync(cancellationToken);
    }
}
