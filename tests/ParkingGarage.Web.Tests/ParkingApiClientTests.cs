using System.Net;
using ParkingGarage.Web.Client;

namespace ParkingGarage.Web.Tests;

public class ParkingApiClientTests
{
    private const string ErrorJson = """
        {
          "name": "GarageFull",
          "statusCode": 409,
          "internalCode": 2001,
          "shortMessage": "Garage is full",
          "detailedMessage": "The garage is full: all 50 spaces are occupied.",
          "traceId": "abc123"
        }
        """;

    [Fact]
    public async Task GetStatusAsync_ReadsTheStatus()
    {
        var handler = StubHandler.Json(HttpStatusCode.OK, """
            {
              "capacity": 50,
              "occupiedSpaces": 1,
              "freeSpaces": 49,
              "cars": [ { "licensePlate": "AB123C", "enteredAt": "2026-12-09T08:15:00Z" } ]
            }
            """);

        var result = await handler.CreateClient().GetStatusAsync();

        Assert.True(result.IsSuccess);
        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.Equal("/status", handler.PathAndQuery);
        Assert.Equal(50, result.Value.Capacity);
        Assert.Equal(49, result.Value.FreeSpaces);
        var car = Assert.Single(result.Value.Cars);
        Assert.Equal("AB123C", car.LicensePlate);
        Assert.Equal(new DateTime(2026, 12, 9, 8, 15, 0, DateTimeKind.Utc), car.EnteredAt);
        Assert.Equal(DateTimeKind.Utc, car.EnteredAt.Kind);
    }

    [Fact]
    public async Task EnterAsync_PostsThePlateAndReadsTheEntry()
    {
        var handler = StubHandler.Json(HttpStatusCode.Created, """{ "licensePlate": "AB123C", "enteredAt": "2026-12-09T08:15:00Z" }""");

        var result = await handler.CreateClient().EnterAsync("ab-123-c");

        Assert.True(result.IsSuccess);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("/entries", handler.PathAndQuery);
        Assert.Equal("""{"licensePlate":"ab-123-c"}""", handler.Body);
        Assert.Equal("AB123C", result.Value.LicensePlate);
    }

    [Fact]
    public async Task ExitAsync_ReadsTheParkingTimeAndTheFee()
    {
        var handler = StubHandler.Json(HttpStatusCode.OK, """
            {
              "licensePlate": "AB123C",
              "enteredAt": "2026-12-09T08:15:00Z",
              "leftAt": "2026-12-09T10:40:30Z",
              "parkingTime": "02:25:30",
              "fee": 4.00,
              "currency": "EUR"
            }
            """);

        var result = await handler.CreateClient().ExitAsync("AB123C");

        Assert.True(result.IsSuccess);
        Assert.Equal("/exits", handler.PathAndQuery);
        Assert.Equal(new TimeSpan(2, 25, 30), result.Value.ParkingTime);
        Assert.Equal(4.00m, result.Value.Fee);
        Assert.Equal("EUR", result.Value.Currency);
    }

    [Fact]
    public async Task GetStaysAsync_SendsTheQueryAndReadsThePage()
    {
        var handler = StubHandler.Json(HttpStatusCode.OK, """
            {
              "items": [
                { "id": "019b0b6c-7d9e-7a3e-9c52-3f2a8f6d1c11", "licensePlate": "AB123C", "enteredAt": "2026-12-09T08:15:00Z",
                  "leftAt": "2026-12-09T10:40:30Z", "parkingTime": "02:25:30", "fee": 4.00 },
                { "id": "019b0b6d-1a2b-7c4d-8e5f-0a1b2c3d4e5f", "licensePlate": "XY987Z", "enteredAt": "2026-12-09T09:00:00Z",
                  "leftAt": null, "parkingTime": null, "fee": null }
              ],
              "page": 2, "pageSize": 2, "totalCount": 5, "totalPages": 3, "currency": "EUR"
            }
            """);

        var result = await handler.CreateClient().GetStaysAsync(new StayQueryModel { Page = 2, PageSize = 2 });

        Assert.True(result.IsSuccess);
        Assert.StartsWith("/stays?page=2&pageSize=2", handler.PathAndQuery);
        Assert.Equal(3, result.Value.TotalPages);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.Equal(4.00m, result.Value.Items[0].Fee);
        Assert.Null(result.Value.Items[1].LeftAt);
        Assert.Null(result.Value.Items[1].Fee);
    }

    [Fact]
    public async Task ErrorAnswer_IsReturnedWithTheCodeAndTheMessagesOfTheApi()
    {
        var handler = StubHandler.Json(HttpStatusCode.Conflict, ErrorJson);

        var result = await handler.CreateClient().EnterAsync("AB123C");

        Assert.False(result.IsSuccess);
        Assert.Equal(2001, result.Error.InternalCode);
        Assert.Equal("GarageFull", result.Error.Name);
        Assert.Equal(409, result.Error.StatusCode);
        Assert.Equal("The garage is full: all 50 spaces are occupied.", result.Error.DetailedMessage);
        Assert.Equal("abc123", result.Error.TraceId);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "<html>Bad gateway</html>")]
    [InlineData(HttpStatusCode.NotFound, "")]
    public async Task ErrorAnswerThatIsNotJson_IsReportedAsUnreadable(HttpStatusCode status, string body)
    {
        var handler = StubHandler.Text(status, body);

        var result = await handler.CreateClient().GetStatusAsync();

        Assert.False(result.IsSuccess);
        Assert.Equal("ApiResponseUnreadable", result.Error.Name);
        Assert.Equal((int)status, result.Error.StatusCode);
    }

    [Fact]
    public async Task SuccessAnswerThatIsNotJson_IsReportedAsUnreadable()
    {
        var handler = StubHandler.Text(HttpStatusCode.OK, "<html>hello</html>");

        var result = await handler.CreateClient().GetStatusAsync();

        Assert.False(result.IsSuccess);
        Assert.Equal("ApiResponseUnreadable", result.Error.Name);
    }

    [Fact]
    public async Task ApiThatIsDown_IsReportedAsUnreachable()
    {
        var handler = StubHandler.Throwing(new HttpRequestException("Connection refused"));

        var result = await handler.CreateClient().GetStatusAsync();

        Assert.False(result.IsSuccess);
        Assert.Equal("ApiUnreachable", result.Error.Name);
        Assert.Equal(0, result.Error.InternalCode);
    }

    [Fact]
    public async Task Timeout_IsReportedAsUnreachable()
    {
        var handler = StubHandler.Throwing(new TaskCanceledException("The request timed out."));

        var result = await handler.CreateClient().GetStatusAsync();

        Assert.False(result.IsSuccess);
        Assert.Equal("ApiUnreachable", result.Error.Name);
    }

    [Fact]
    public async Task CancellationByTheCaller_IsNotHidden()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var handler = StubHandler.Throwing(new TaskCanceledException());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => handler.CreateClient().GetStatusAsync(cancellation.Token));
    }

    [Fact]
    public async Task GetHealthAsync_Healthy_ReadsTheReport()
    {
        var handler = StubHandler.Json(HttpStatusCode.OK, """
            {
              "status": "Healthy",
              "totalDurationMs": 4,
              "checks": [ { "name": "database", "status": "Healthy", "description": "The database answers.", "durationMs": 3 } ]
            }
            """);

        var health = await handler.CreateClient().GetHealthAsync();

        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.Equal("/health/ready", handler.PathAndQuery);
        Assert.True(health.IsHealthy);
        Assert.True(health.IsReachable);
        Assert.Equal("database", Assert.Single(health.Checks).Name);
    }

    [Fact]
    public async Task GetHealthAsync_ServiceUnavailable_ReadsTheFailedCheck()
    {
        var handler = StubHandler.Json(HttpStatusCode.ServiceUnavailable, """
            {
              "status": "Unhealthy",
              "totalDurationMs": 3001,
              "checks": [ { "name": "database", "status": "Unhealthy", "description": "The database does not answer.", "durationMs": 3000 } ]
            }
            """);

        var health = await handler.CreateClient().GetHealthAsync();

        Assert.False(health.IsHealthy);
        Assert.True(health.IsReachable);
        Assert.Equal("The database does not answer.", Assert.Single(health.Checks).Description);
    }

    [Fact]
    public async Task GetHealthAsync_ApiStopped_IsUnreachable()
    {
        var handler = StubHandler.Throwing(new HttpRequestException("Connection refused"));

        var health = await handler.CreateClient().GetHealthAsync();

        Assert.False(health.IsHealthy);
        Assert.False(health.IsReachable);
    }

    [Fact]
    public async Task GetHealthAsync_Timeout_IsUnreachable()
    {
        var handler = StubHandler.Throwing(new TaskCanceledException("The request timed out."));

        var health = await handler.CreateClient().GetHealthAsync();

        Assert.False(health.IsReachable);
    }

    [Fact]
    public async Task GetHealthAsync_AnswerThatIsNotJson_IsUnreachable()
    {
        var handler = StubHandler.Text(HttpStatusCode.BadGateway, "<html>Bad gateway</html>");

        var health = await handler.CreateClient().GetHealthAsync();

        Assert.False(health.IsReachable);
    }
}
