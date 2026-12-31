using Microsoft.AspNetCore.Mvc;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Api.Services;

namespace SuretyBondTracker.Api.Controllers;

[ApiController]
[Route("api/principals")]
public class PrincipalsController(PrincipalService principalService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PrincipalResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await principalService.GetAllAsync(cancellationToken));
}
