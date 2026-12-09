using System.Net;
using ParkingGarage.Api.Contracts;
using ParkingGarage.Domain;
using ParkingGarage.IntegrationTests.Infrastructure;

namespace ParkingGarage.IntegrationTests;

[Collection(ParkingApiCollection.Name)]
public sealed class StaysTests(ParkingApiFixture fixture) : ParkingApiTestBase(fixture)
{
    private static readonly string[] OldestFirst = ["AA111A", "BB222B", "AA333C", "CC444D", "BB555E", "DD666F"];
    private static readonly string[] NewestFirst = ["DD666F", "BB555E", "CC444D", "AA333C", "BB222B", "AA111A"];

    private Dictionary<string, DateTime> enteredAt = [];

    private async Task SeedAsync()
    {
        enteredAt = [];
        enteredAt["AA111A"] = await ParkAsync("AA111A", minutes: 20);
        enteredAt["BB222B"] = await ParkAsync("BB222B", minutes: 91);
        enteredAt["AA333C"] = await ParkAsync("AA333C", minutes: 31);
        enteredAt["CC444D"] = await ParkAsync("CC444D", minutes: 451);
        enteredAt["BB555E"] = await ParkAsync("BB555E", minutes: 151);
        enteredAt["DD666F"] = (await Api.EnterSuccessfullyAsync("DD666F")).EnteredAt;
    }

    private async Task<DateTime> ParkAsync(string licensePlate, int minutes)
    {
        var entry = await Api.EnterSuccessfullyAsync(licensePlate);
        Clock.Advance(TimeSpan.FromMinutes(minutes));
        (await Api.ExitAsync(licensePlate)).EnsureSuccessStatusCode();

        return entry.EnteredAt;
    }

    private static string[] Plates(StayPageResponse page) =>
        page.Items.Select(item => item.LicensePlate).ToArray();

    private static string Utc(DateTime value) => Uri.EscapeDataString(value.ToString("O"));

    [Fact]
    public async Task Stays_NoStaysYet_ReturnsAnEmptyPage()
    {
        var page = await Api.GetStayPageAsync();

        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalCount);
        Assert.Equal(0, page.TotalPages);
        Assert.Equal(1, page.Page);
    }

    [Fact]
    public async Task Stays_WithoutParameters_ReturnsAllStaysNewestFirst()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync();

        Assert.Equal(NewestFirst, Plates(page));
        Assert.Equal(6, page.TotalCount);
        Assert.Equal(1, page.TotalPages);
        Assert.Equal(1, page.Page);
        Assert.Equal(25, page.PageSize);
        Assert.Equal("EUR", page.Currency);
    }

    [Fact]
    public async Task Stays_LeftStay_ContainsTheTimesTheParkingTimeAndTheFee()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync("licensePlate=BB555E");

        var stay = Assert.Single(page.Items);
        Assert.Equal(enteredAt["BB555E"], stay.EnteredAt);
        Assert.Equal(DateTimeKind.Utc, stay.EnteredAt.Kind);
        Assert.Equal(stay.EnteredAt.AddMinutes(151), stay.LeftAt);
        Assert.Equal(TimeSpan.FromMinutes(151), stay.ParkingTime);
        Assert.Equal(6m, stay.Fee);
        Assert.NotEqual(Guid.Empty, stay.Id);
    }

    [Fact]
    public async Task Stays_CarThatIsInside_HasNoExitTimeParkingTimeOrFee()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync("licensePlate=DD666F");

        var stay = Assert.Single(page.Items);
        Assert.Null(stay.LeftAt);
        Assert.Null(stay.ParkingTime);
        Assert.Null(stay.Fee);
    }

    [Fact]
    public async Task Stays_Paging_SplitsTheStaysWithoutGapsOrOverlap()
    {
        await SeedAsync();

        var first = await Api.GetStayPageAsync("page=1&pageSize=4");
        var second = await Api.GetStayPageAsync("page=2&pageSize=4");

        Assert.Equal(4, first.Items.Count);
        Assert.Equal(2, second.Items.Count);
        Assert.All(new[] { first, second }, page =>
        {
            Assert.Equal(6, page.TotalCount);
            Assert.Equal(2, page.TotalPages);
            Assert.Equal(4, page.PageSize);
        });
        Assert.Equal(NewestFirst, Plates(first).Concat(Plates(second)).ToArray());
    }

    [Fact]
    public async Task Stays_PageAfterTheLastOne_IsEmptyButNotAnError()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync("page=9&pageSize=4");

        Assert.Empty(page.Items);
        Assert.Equal(6, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal(9, page.Page);
    }

    [Theory]
    [InlineData("status=Inside", new[] { "DD666F" })]
    [InlineData("status=left", new[] { "BB555E", "CC444D", "AA333C", "BB222B", "AA111A" })]
    [InlineData("status=All&pageSize=2", new[] { "DD666F", "BB555E" })]
    public async Task Stays_FilterByStatus(string query, string[] expectedPlates)
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync(query);

        Assert.Equal(expectedPlates, Plates(page));
    }

    [Theory]
    [InlineData("licensePlate=aa", new[] { "AA333C", "AA111A" })]
    [InlineData("licensePlate=A-A%201", new[] { "AA111A" })]
    [InlineData("licensePlate=555", new[] { "BB555E" })]
    [InlineData("licensePlate=ZZZ", new string[0])]
    public async Task Stays_FilterByPlateText_IgnoresCaseSpacesAndHyphens(string query, string[] expectedPlates)
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync(query);

        Assert.Equal(expectedPlates, Plates(page));
        Assert.Equal(expectedPlates.Length, page.TotalCount);
    }

    [Fact]
    public async Task Stays_FilterByEntryTime_IncludesBothEnds()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync($"from={Utc(enteredAt["BB222B"])}&to={Utc(enteredAt["CC444D"])}");

        Assert.Equal(new[] { "CC444D", "AA333C", "BB222B" }, Plates(page));
    }

    [Fact]
    public async Task Stays_FiltersCanBeCombined()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync($"status=Left&licensePlate=B&from={Utc(enteredAt["AA333C"])}");

        Assert.Equal(new[] { "BB555E" }, Plates(page));
    }

    [Fact]
    public async Task Stays_SortByFeeDescending_PutsTheHighestFeeFirst()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync("status=Left&sortBy=Fee&sortDirection=Descending");

        Assert.Equal(new[] { "CC444D", "BB555E", "BB222B", "AA333C", "AA111A" }, Plates(page));
        Assert.Equal(new decimal?[] { 15m, 6m, 4m, 2m, 0m }, page.Items.Select(item => item.Fee).ToArray());
    }

    [Fact]
    public async Task Stays_SortByLicensePlateAscending()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync("sortBy=LicensePlate&sortDirection=Ascending");

        Assert.Equal(new[] { "AA111A", "AA333C", "BB222B", "BB555E", "CC444D", "DD666F" }, Plates(page));
    }

    [Fact]
    public async Task Stays_SortByEntryTimeAscending_ListsTheOldestFirst()
    {
        await SeedAsync();

        var page = await Api.GetStayPageAsync("sortBy=EnteredAt&sortDirection=Ascending");

        Assert.Equal(OldestFirst, Plates(page));
    }

    [Fact]
    public async Task Stays_CarThatCameTwice_HasTwoRows()
    {
        await ParkAsync("AB123C", minutes: 40);
        await ParkAsync("AB123C", minutes: 10);

        var page = await Api.GetStayPageAsync("licensePlate=AB123C");

        Assert.Equal(2, page.TotalCount);
        Assert.Equal(new decimal?[] { 0m, 2m }, page.Items.Select(item => item.Fee).ToArray());
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("page=-3")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=101")]
    [InlineData("pageSize=100000")]
    [InlineData("licensePlate=ABCDEFGHIJKLM")]
    public async Task Stays_ValuesOutOfRange_Return400WithTheStayQueryCode(string query)
    {
        var response = await Api.GetStaysAsync(query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(ErrorCodes.InvalidStayQuery, error.InternalCode);
        Assert.Equal("InvalidStayQuery", error.Name);
        Assert.False(string.IsNullOrWhiteSpace(error.DetailedMessage));
        Assert.False(string.IsNullOrWhiteSpace(error.TraceId));
    }

    [Fact]
    public async Task Stays_FromAfterTo_Returns400WithTheStayQueryCode()
    {
        var response = await Api.GetStaysAsync("from=2026-12-10T00:00:00Z&to=2026-12-09T00:00:00Z");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ErrorCodes.InvalidStayQuery, (await response.ReadErrorAsync()).InternalCode);
    }

    [Theory]
    [InlineData("page=abc")]
    [InlineData("pageSize=ten")]
    [InlineData("status=Nope")]
    [InlineData("sortBy=Colour")]
    [InlineData("sortDirection=Sideways")]
    [InlineData("from=yesterday")]
    public async Task Stays_ValuesThatCannotBeRead_Return400WithTheValidationCode(string query)
    {
        var response = await Api.GetStaysAsync(query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(ErrorCodes.ValidationError, (await response.ReadErrorAsync()).InternalCode);
    }
}
