namespace ParkingGarage.Web.Client;

public sealed record ApiError(
    string Name,
    int StatusCode,
    int InternalCode,
    string ShortMessage,
    string DetailedMessage,
    string? TraceId)
{
    public static ApiError Unreachable() => new(
        "ApiUnreachable",
        0,
        0,
        "The API is not reachable",
        "The parking API did not answer. Check that it is running and that ParkingApi:BaseUrl is correct.",
        null);

    public static ApiError Unreadable(int statusCode) => new(
        "ApiResponseUnreadable",
        statusCode,
        0,
        "Unexpected answer from the API",
        $"The parking API answered with status {statusCode} and a body that could not be read.",
        null);
}
