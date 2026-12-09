using System.Net;
using System.Text.Json;
using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

[Collection(ParkingApiCollection.Name)]
public sealed class SwaggerTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    private async Task<JsonDocument> GetSwaggerDocumentAsync()
    {
        var response = await Api.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("/entries", "post")]
    [InlineData("/exits", "post")]
    [InlineData("/status", "get")]
    [InlineData("/stays", "get")]
    public async Task SwaggerDocument_ContainsTheEndpoints(string path, string method)
    {
        using var document = await GetSwaggerDocumentAsync();

        var paths = document.RootElement.GetProperty("paths");

        Assert.True(paths.TryGetProperty(path, out var pathItem), $"{path} is missing");
        Assert.True(pathItem.TryGetProperty(method, out _), $"{method} {path} is missing");
    }

    [Theory]
    [InlineData("/entries", "post", "A car enters the garage.")]
    [InlineData("/exits", "post", "A car leaves the garage.")]
    [InlineData("/status", "get", "Returns the free spaces and the cars that are inside.")]
    [InlineData("/stays", "get", "Returns the history of stays, one page at a time.")]
    public async Task SwaggerDocument_ShowsTheEndpointDocumentation(string path, string method, string expectedSummary)
    {
        using var document = await GetSwaggerDocumentAsync();

        var operation = document.RootElement.GetProperty("paths").GetProperty(path).GetProperty(method);

        Assert.Equal(expectedSummary, operation.GetProperty("summary").GetString());
        Assert.Contains("Sample", operation.GetProperty("description").GetString());
    }

    [Theory]
    [InlineData("/entries", "post", new[] { "201", "400", "409", "500" })]
    [InlineData("/exits", "post", new[] { "200", "400", "404", "500" })]
    [InlineData("/status", "get", new[] { "200", "500" })]
    [InlineData("/stays", "get", new[] { "200", "400", "500" })]
    public async Task SwaggerDocument_ListsTheResponseCodes(string path, string method, string[] expectedCodes)
    {
        using var document = await GetSwaggerDocumentAsync();

        var responses = document.RootElement.GetProperty("paths").GetProperty(path).GetProperty(method).GetProperty("responses");
        var codes = responses.EnumerateObject().Select(response => response.Name).ToArray();

        foreach (var code in expectedCodes)
        {
            Assert.Contains(code, codes);
        }
    }

    [Fact]
    public async Task SwaggerDocument_DescribesTheQueryParametersOfTheHistory()
    {
        using var document = await GetSwaggerDocumentAsync();

        var parameters = document.RootElement.GetProperty("paths").GetProperty("/stays").GetProperty("get").GetProperty("parameters");
        var names = parameters.EnumerateArray().Select(parameter => parameter.GetProperty("name").GetString()).ToArray();

        foreach (var name in new[] { "page", "pageSize", "licensePlate", "status", "from", "to", "sortBy", "sortDirection" })
        {
            Assert.Contains(name, names);
        }
    }

    [Fact]
    public async Task SwaggerDocument_DescribesTheErrorResponse()
    {
        using var document = await GetSwaggerDocumentAsync();

        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");

        Assert.True(schemas.TryGetProperty("ErrorResponse", out var errorSchema));
        var properties = errorSchema.GetProperty("properties");
        foreach (var name in new[] { "name", "statusCode", "internalCode", "shortMessage", "detailedMessage", "traceId" })
        {
            Assert.True(properties.TryGetProperty(name, out _), $"{name} is missing");
        }
    }

    [Fact]
    public async Task SwaggerUi_IsServed()
    {
        var response = await Api.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
