using Microsoft.AspNetCore.Mvc;
using SuretyBondTracker.Api.Dtos;
using SuretyBondTracker.Api.Services;

namespace SuretyBondTracker.Api.Controllers;

[ApiController]
[Route("api/bonds")]
public class BondsController(BondService bondService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BondResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await bondService.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<BondResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BondResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var bond = await bondService.GetByIdAsync(id, cancellationToken);
        return bond is null ? NotFound() : bond;
    }

    [HttpPost]
    [ProducesResponseType<BondResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BondResponse>> Create(
        CreateBondRequest request, CancellationToken cancellationToken)
    {
        var result = await bondService.CreateAsync(request, cancellationToken);
        if (result.Bond is { } bond)
        {
            return CreatedAtAction(nameof(GetById), new { id = bond.Id }, bond);
        }

        var statusCode = result.Error == CreateBondError.DuplicateBondNumber
            ? StatusCodes.Status409Conflict
            : StatusCodes.Status400BadRequest;
        return Problem(detail: result.Message, statusCode: statusCode);
    }
}
