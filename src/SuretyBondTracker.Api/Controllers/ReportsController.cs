using Microsoft.AspNetCore.Mvc;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Api.Services;

namespace SuretyBondTracker.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(ReportService reportService) : ControllerBase
{
    /// <summary>Bond count and premium total by type. Cancelled bonds are left out.</summary>
    [HttpGet("bond-summary")]
    public async Task<ActionResult<IReadOnlyList<BondTypeSummary>>> GetBondSummary(
        CancellationToken cancellationToken) =>
        Ok(await reportService.GetSummaryByTypeAsync(cancellationToken));

    /// <summary>Active and Expiring bonds that expire in the next 30 days, soonest first.</summary>
    [HttpGet("expiring-bonds")]
    public async Task<ActionResult<IReadOnlyList<BondResponse>>> GetExpiringBonds(
        CancellationToken cancellationToken) =>
        Ok(await reportService.GetExpiringAsync(cancellationToken));
}
