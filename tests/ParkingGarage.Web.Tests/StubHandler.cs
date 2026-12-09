using System.Net;
using System.Text;

namespace ParkingGarage.Web.Tests;

internal sealed class StubHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
{
    public HttpMethod? Method { get; private set; }

    public string? PathAndQuery { get; private set; }

    public string? Body { get; private set; }

    public static StubHandler Json(HttpStatusCode status, string json) =>
        new(_ => Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        }));

    public static StubHandler Text(HttpStatusCode status, string text) =>
        new(_ => Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(text, Encoding.UTF8, "text/html"),
        }));

    public static StubHandler Throwing(Exception exception) =>
        new(_ => throw exception);

    public ParkingGarage.Web.Client.ParkingApiClient CreateClient() =>
        new(new HttpClient(this) { BaseAddress = new Uri("http://api.test/") });

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Method = request.Method;
        PathAndQuery = request.RequestUri!.PathAndQuery;
        Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

        return await respond(request);
    }
}
