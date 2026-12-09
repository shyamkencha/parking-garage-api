using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ParkingGarage.Web.Client;

public sealed class ParkingApiClient(HttpClient http)
{
    public Task<ApiResult<StatusModel>> GetStatusAsync(CancellationToken cancellationToken = default) =>
        SendAsync<StatusModel>(HttpMethod.Get, "status", null, cancellationToken);

    public Task<ApiResult<EntryModel>> EnterAsync(string licensePlate, CancellationToken cancellationToken = default) =>
        SendAsync<EntryModel>(HttpMethod.Post, "entries", new LicensePlateRequest(licensePlate), cancellationToken);

    public Task<ApiResult<ExitModel>> ExitAsync(string licensePlate, CancellationToken cancellationToken = default) =>
        SendAsync<ExitModel>(HttpMethod.Post, "exits", new LicensePlateRequest(licensePlate), cancellationToken);

    public Task<ApiResult<StayPageModel>> GetStaysAsync(StayQueryModel query, CancellationToken cancellationToken = default) =>
        SendAsync<StayPageModel>(HttpMethod.Get, "stays" + query.ToQueryString(), null, cancellationToken);

    public async Task<HealthModel> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await http.GetAsync("health/ready", cancellationToken);

            if (response.StatusCode is HttpStatusCode.OK or HttpStatusCode.ServiceUnavailable)
            {
                var health = await response.Content.ReadFromJsonAsync<HealthModel>(JsonSerializerOptions.Web, cancellationToken);
                if (health is not null)
                {
                    return health;
                }
            }

            return HealthModel.Unreachable();
        }
        catch (HttpRequestException)
        {
            return HealthModel.Unreachable();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return HealthModel.Unreachable();
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return HealthModel.Unreachable();
        }
    }

    private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(method, path);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body, mediaType: null, options: JsonSerializerOptions.Web);
            }

            using var response = await http.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<T>.Failure(await ReadErrorAsync(response, cancellationToken));
            }

            var value = await response.Content.ReadFromJsonAsync<T>(JsonSerializerOptions.Web, cancellationToken);
            return value is null
                ? ApiResult<T>.Failure(ApiError.Unreadable((int)response.StatusCode))
                : ApiResult<T>.Success(value);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure(ApiError.Unreachable());
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ApiResult<T>.Failure(ApiError.Unreachable());
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return ApiResult<T>.Failure(ApiError.Unreadable(0));
        }
    }

    private static async Task<ApiError> ReadErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ApiError>(JsonSerializerOptions.Web, cancellationToken);
            if (error is { Name: not null, DetailedMessage: not null })
            {
                return error;
            }
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
        }

        return ApiError.Unreadable((int)response.StatusCode);
    }
}
