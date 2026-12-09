using System.Net.Http.Json;
using System.Text;
using ParkingGarage.Api.Contracts;

namespace ParkingGarage.IntegrationTests.Infrastructure;

public sealed class ParkingApiClient(HttpClient http)
{
    public Task<HttpResponseMessage> EnterAsync(string licensePlate) =>
        http.PostAsJsonAsync("/entries", new { licensePlate });

    public Task<HttpResponseMessage> ExitAsync(string licensePlate) =>
        http.PostAsJsonAsync("/exits", new { licensePlate });

    public Task<HttpResponseMessage> PostJsonAsync(string path, string json) =>
        http.PostAsync(path, new StringContent(json, Encoding.UTF8, "application/json"));

    public Task<HttpResponseMessage> GetAsync(string path) => http.GetAsync(path);

    public async Task<StatusResponse> GetStatusAsync()
    {
        var response = await http.GetAsync("/status");
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<StatusResponse>())!;
    }

    public Task<HttpResponseMessage> GetStaysAsync(string query = "") =>
        http.GetAsync(string.IsNullOrEmpty(query) ? "/stays" : $"/stays?{query}");

    public async Task<StayPageResponse> GetStayPageAsync(string query = "")
    {
        var response = await GetStaysAsync(query);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<StayPageResponse>())!;
    }

    public async Task<EntryResponse> EnterSuccessfullyAsync(string licensePlate)
    {
        var response = await EnterAsync(licensePlate);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<EntryResponse>())!;
    }
}
