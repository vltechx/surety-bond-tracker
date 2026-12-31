using Microsoft.EntityFrameworkCore;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Data;

namespace SuretyBondTracker.Api.Services;

public class PrincipalService(BondDbContext db)
{
    public async Task<IReadOnlyList<PrincipalResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        await db.Principals
            .OrderBy(p => p.Name)
            .Select(p => new PrincipalResponse(p.Id, p.Name, p.ApprovedLimit))
            .ToListAsync(cancellationToken);
}
