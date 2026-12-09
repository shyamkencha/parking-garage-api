using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Api.Mapping;
using ParkingGarage.Application.Parking;

namespace ParkingGarage.Api.Controllers;

/// <summary>Registers cars that leave the garage and returns the fee.</summary>
[ApiController]
[Route("exits")]
[Consumes("application/json")]
[Produces("application/json")]
public sealed class ExitsController(IParkingService parkingService) : ControllerBase
{
    /// <include file="../Docs/ExitsController.xml" path="docs/member[@name='RegisterExit']/*" />
    [HttpPost]
    [ProducesResponseType<ExitResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ExitResponse>> RegisterExit(LicensePlateRequest request, CancellationToken cancellationToken)
    {
        var response = await parkingService.ExitAsync(request.LicensePlate, cancellationToken);
        return Ok(response.ToResponse());
    }
}
