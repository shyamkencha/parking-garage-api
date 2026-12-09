using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Api.Mapping;
using ParkingGarage.Application.Parking;

namespace ParkingGarage.Api.Controllers;

/// <summary>Registers cars that enter the garage.</summary>
[ApiController]
[Route("entries")]
[Consumes("application/json")]
[Produces("application/json")]
public sealed class EntriesController(IParkingService parkingService) : ControllerBase
{
    /// <include file="../Docs/EntriesController.xml" path="docs/member[@name='RegisterEntry']/*" />
    [HttpPost]
    [ProducesResponseType<EntryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RegisterEntry(LicensePlateRequest request, CancellationToken cancellationToken)
    {
        var response = await parkingService.EnterAsync(request.LicensePlate, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response.ToResponse());
    }
}
