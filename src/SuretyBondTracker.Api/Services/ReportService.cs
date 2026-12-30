using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Api.Data;
using SuretyBondTracker.Api.Dtos;

namespace SuretyBondTracker.Api.Services;

public class ReportService(BondDbContext db)
{
    public async Task<IReadOnlyList<BondTypeSummary>> GetSummaryByTypeAsync(CancellationToken cancellationToken) =>
        await db.Database
            .SqlQuery<BondTypeSummary>($"EXEC dbo.usp_BondSummaryByType")
            .ToListAsync(cancellationToken);
}
