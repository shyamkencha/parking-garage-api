using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Api.ErrorHandling;
using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.UnitTests.Api;

public class ExceptionHandlingMiddlewareTests
{
    private readonly ErrorCatalog catalog = new(Options.Create(ShippedErrorCatalog.Load()));
    private readonly FakeLogger<ExceptionHandlingMiddleware> logger = new();

    private sealed record Outcome(int StatusCode, string Body, ErrorResponse? Error);

    private async Task<Outcome> InvokeAsync(RequestDelegate next, CancellationToken requestAborted = default)
    {
        var context = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().BuildServiceProvider(),
            RequestAborted = requestAborted,
        };
        context.Response.Body = new MemoryStream();

        await new ExceptionHandlingMiddleware(next, catalog, logger).InvokeAsync(context);

        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        var error = body.Length > 0 ? JsonSerializer.Deserialize<ErrorResponse>(body, JsonSerializerOptions.Web) : null;

        return new Outcome(context.Response.StatusCode, body, error);
    }

    private Task<Outcome> InvokeThrowingAsync(Exception exception) =>
        InvokeAsync(_ => throw exception);

    [Fact]
    public async Task NoException_PassesTheRequestThrough()
    {
        var called = false;

        var outcome = await InvokeAsync(_ =>
        {
            called = true;
            return Task.CompletedTask;
        });

        Assert.True(called);
        Assert.Equal(StatusCodes.Status200OK, outcome.StatusCode);
        Assert.Empty(outcome.Body);
        Assert.Empty(logger.Collector.GetSnapshot());
    }

    [Fact]
    public async Task GarageFull_Returns409WithTheCapacity()
    {
        var outcome = await InvokeThrowingAsync(new GarageFullException(50));

        Assert.Equal(409, outcome.StatusCode);
        Assert.NotNull(outcome.Error);
        Assert.Equal(ErrorCodes.GarageFull, outcome.Error.InternalCode);
        Assert.Equal(409, outcome.Error.StatusCode);
        Assert.Contains("50", outcome.Error.DetailedMessage);
    }

    [Fact]
    public async Task VehicleAlreadyInside_Returns409WithThePlate()
    {
        var outcome = await InvokeThrowingAsync(new VehicleAlreadyInsideException("AB123C"));

        Assert.Equal(409, outcome.StatusCode);
        Assert.NotNull(outcome.Error);
        Assert.Equal(ErrorCodes.VehicleAlreadyInside, outcome.Error.InternalCode);
        Assert.Contains("AB123C", outcome.Error.DetailedMessage);
    }

    [Fact]
    public async Task VehicleNotInside_Returns404WithThePlate()
    {
        var outcome = await InvokeThrowingAsync(new VehicleNotInsideException("AB123C"));

        Assert.Equal(404, outcome.StatusCode);
        Assert.NotNull(outcome.Error);
        Assert.Equal(ErrorCodes.VehicleNotInside, outcome.Error.InternalCode);
        Assert.Contains("AB123C", outcome.Error.DetailedMessage);
    }

    [Fact]
    public async Task InvalidLicensePlate_Returns400WithTheReason()
    {
        var outcome = await InvokeThrowingAsync(new InvalidLicensePlateException("The license plate must not be empty."));

        Assert.Equal(400, outcome.StatusCode);
        Assert.NotNull(outcome.Error);
        Assert.Equal(ErrorCodes.InvalidLicensePlate, outcome.Error.InternalCode);
        Assert.Equal("The license plate must not be empty.", outcome.Error.DetailedMessage);
    }

    [Fact]
    public async Task ErrorResponse_ContainsATraceId()
    {
        var outcome = await InvokeThrowingAsync(new GarageFullException(50));

        Assert.NotNull(outcome.Error);
        Assert.False(string.IsNullOrWhiteSpace(outcome.Error.TraceId));
    }

    [Fact]
    public async Task ErrorResponse_UsesCamelCaseNames()
    {
        var outcome = await InvokeThrowingAsync(new GarageFullException(50));

        using var json = JsonDocument.Parse(outcome.Body);
        var names = json.RootElement.EnumerateObject().Select(property => property.Name).ToArray();

        Assert.Equal(new[] { "name", "statusCode", "internalCode", "shortMessage", "detailedMessage", "traceId" }, names);
    }

    [Fact]
    public async Task RuleViolation_IsLoggedAsInformation()
    {
        await InvokeThrowingAsync(new GarageFullException(50));

        var record = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(LogLevel.Information, record.Level);
        Assert.Null(record.Exception);
    }

    [Fact]
    public async Task UnexpectedException_Returns500WithoutLeakingDetails()
    {
        var outcome = await InvokeThrowingAsync(new InvalidOperationException("password=secret"));

        Assert.Equal(500, outcome.StatusCode);
        Assert.NotNull(outcome.Error);
        Assert.Equal(ErrorCodes.InternalServerError, outcome.Error.InternalCode);
        Assert.DoesNotContain("secret", outcome.Body);
    }

    [Fact]
    public async Task UnexpectedException_IsLoggedAsErrorWithTheException()
    {
        await InvokeThrowingAsync(new InvalidOperationException("password=secret"));

        var record = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(LogLevel.Error, record.Level);
        Assert.IsType<InvalidOperationException>(record.Exception);
    }

    [Fact]
    public async Task ClientDisconnected_WritesNoResponseAndLogsNothing()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        var outcome = await InvokeAsync(
            _ => throw new OperationCanceledException(cancellation.Token),
            cancellation.Token);

        Assert.Empty(outcome.Body);
        Assert.Equal(StatusCodes.Status200OK, outcome.StatusCode);
        Assert.Empty(logger.Collector.GetSnapshot());
    }

    [Fact]
    public async Task CancellationWhileTheClientIsStillConnected_IsAnUnexpectedError()
    {
        var outcome = await InvokeThrowingAsync(new OperationCanceledException());

        Assert.Equal(500, outcome.StatusCode);
    }
}
