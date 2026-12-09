using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Api.ErrorHandling;

/// <summary>
/// Turns the rule violations of the garage into problem details responses (RFC 9457).
/// Any other exception is left to the default handler, which answers with a 500.
/// </summary>
public sealed class ParkingExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            InvalidLicensePlateException => (StatusCodes.Status400BadRequest, "Invalid license plate"),
            VehicleNotInsideException => (StatusCodes.Status404NotFound, "Car is not inside the garage"),
            VehicleAlreadyInsideException => (StatusCodes.Status409Conflict, "Car is already inside the garage"),
            GarageFullException => (StatusCodes.Status409Conflict, "Garage is full"),
            _ => (0, string.Empty),
        };

        if (status == 0)
        {
            return false;
        }

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception.Message,
            },
        });
    }
}
