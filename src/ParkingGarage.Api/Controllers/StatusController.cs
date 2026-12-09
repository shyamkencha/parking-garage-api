using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Api.Mapping;
using ParkingGarage.Application.Parking;

namespace ParkingGarage.Api.Controllers;

/// <summary>Shows how busy the garage is.</summary>
[ApiController]
[Route("status")]
[Produces("application/json")]
public sealed class StatusController(IParkingService parkingService) : ControllerBase
{
    /// <include file="../Docs/StatusController.xml" path="docs/member[@name='GetStatus']/*" />
    [HttpGet]
    [ProducesResponseType<StatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<StatusResponse>> GetStatus(CancellationToken cancellationToken)
    {
        var response = await parkingService.GetStatusAsync(cancellationToken);
        return Ok(response.ToResponse());
    }
}
