using System.Diagnostics;
using ParkingGarage.Api.Contracts;

namespace ParkingGarage.Api.ErrorHandling;

public static class ErrorResponseExtensions
{
    public static ErrorResponse WithTraceId(this ErrorResponse error, HttpContext context) =>
        error with { TraceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier };
}
