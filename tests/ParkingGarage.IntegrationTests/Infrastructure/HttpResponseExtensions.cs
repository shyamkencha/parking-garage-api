using System.Net.Http.Json;
using ParkingGarage.Api.Contracts;

namespace ParkingGarage.IntegrationTests.Infrastructure;

public static class HttpResponseExtensions
{
    public static async Task<ErrorResponse> ReadErrorAsync(this HttpResponseMessage response)
    {
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();

        return error ?? throw new InvalidOperationException("The response does not contain an error body.");
    }
}
