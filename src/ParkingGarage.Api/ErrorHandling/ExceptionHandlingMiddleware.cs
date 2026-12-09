using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.Api.ErrorHandling;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    IErrorCatalog errorCatalog,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            var error = exception switch
            {
                ParkingException parkingException => HandleRuleViolation(parkingException),
                _ => HandleUnexpected(exception),
            };

            context.Response.StatusCode = error.StatusCode;
            await context.Response.WriteAsJsonAsync(error.WithTraceId(context), context.RequestAborted);
        }
    }

    private Contracts.ErrorResponse HandleRuleViolation(ParkingException exception)
    {
        logger.LogInformation("Request rejected with error {ErrorCode}: {Message}", exception.ErrorCode, exception.Message);
        return errorCatalog.Create(exception.ErrorCode, exception.MessageArgs);
    }

    private Contracts.ErrorResponse HandleUnexpected(Exception exception)
    {
        logger.LogError(exception, "Unhandled exception");
        return errorCatalog.Create(ErrorCodes.InternalServerError);
    }
}
