using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Api.Mapping;
using ParkingGarage.Application.Stays;

namespace ParkingGarage.Api.Controllers;

/// <summary>History of the visits to the garage.</summary>
[ApiController]
[Route("stays")]
[Produces("application/json")]
public sealed class StaysController(IStayHistoryService stayHistory) : ControllerBase
{
    /// <include file="../Docs/StaysController.xml" path="docs/member[@name='GetStays']/*" />
    [HttpGet]
    [ProducesResponseType<StayPageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<StayPageResponse>> GetStays(
        [FromQuery] StayHistoryRequest request,
        CancellationToken cancellationToken)
    {
        var query = new StayHistoryQuery(
            request.Page,
            request.PageSize,
            request.LicensePlate,
            request.Status,
            request.From,
            request.To,
            request.SortBy,
            request.SortDirection);

        var page = await stayHistory.SearchAsync(query, cancellationToken);
        return Ok(page.ToResponse());
    }
}
