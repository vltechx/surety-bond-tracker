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
}
