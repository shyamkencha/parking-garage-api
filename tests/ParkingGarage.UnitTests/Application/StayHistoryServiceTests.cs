using Microsoft.Extensions.Options;
using Moq;
using ParkingGarage.Application.Abstractions;
using ParkingGarage.Application.Configuration;
using ParkingGarage.Application.Stays;
using ParkingGarage.Domain;
using ParkingGarage.Domain.Exceptions;

namespace ParkingGarage.UnitTests.Application;

public class StayHistoryServiceTests
{
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;

    private static readonly DateTimeOffset Now = new(2026, 12, 9, 8, 0, 0, TimeSpan.Zero);

    private readonly Mock<IParkingStayQueries> queries = new();
    private readonly StayHistoryService service;
    private StaySearchCriteria? searched;

    public StayHistoryServiceTests()
    {
        queries
            .Setup(q => q.SearchAsync(It.IsAny<StaySearchCriteria>(), It.IsAny<CancellationToken>()))
            .Callback<StaySearchCriteria, CancellationToken>((criteria, _) => searched = criteria)
            .ReturnsAsync(new StaySearchResult([], 0));

        service = new StayHistoryService(
            queries.Object,
            Options.Create(new StayHistoryOptions { DefaultPageSize = DefaultPageSize, MaxPageSize = MaxPageSize }),
            Options.Create(new GarageOptions { Capacity = 3, Currency = "EUR", Tariff = new ParkingTariff() }));
    }

    private Task<StayHistoryPage> SearchAsync(StayHistoryQuery query) =>
        service.SearchAsync(query, CancellationToken.None);

    [Fact]
    public async Task SearchAsync_NoPageSize_UsesTheConfiguredDefault()
    {
        var page = await SearchAsync(new StayHistoryQuery());

        Assert.Equal(DefaultPageSize, searched!.PageSize);
        Assert.Equal(DefaultPageSize, page.PageSize);
        Assert.Equal(1, page.Page);
    }

    [Fact]
    public async Task SearchAsync_PassesTheQueryOnToTheDatabase()
    {
        var from = Now.AddDays(-1);
        var to = Now;

        await SearchAsync(new StayHistoryQuery(
            Page: 3,
            PageSize: 10,
            LicensePlate: "ab-1 2",
            Status: StayStatus.Left,
            From: from,
            To: to,
            SortBy: StaySortField.Fee,
            SortDirection: SortDirection.Ascending));

        Assert.Equal(
            new StaySearchCriteria(3, 10, "AB12", StayStatus.Left, from, to, StaySortField.Fee, SortDirection.Ascending),
            searched);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(MaxPageSize)]
    public async Task SearchAsync_PageSizeWithinTheLimits_IsAccepted(int pageSize)
    {
        var page = await SearchAsync(new StayHistoryQuery(PageSize: pageSize));

        Assert.Equal(pageSize, page.PageSize);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" - ")]
    public async Task SearchAsync_EmptyPlateFilter_MeansNoFilter(string? licensePlate)
    {
        await SearchAsync(new StayHistoryQuery(LicensePlate: licensePlate));

        Assert.Null(searched!.LicensePlateText);
    }

    [Fact]
    public async Task SearchAsync_ReturnsTheRowsTheTotalAndTheCurrency()
    {
        var item = new StayHistoryItem(Guid.NewGuid(), "AB123C", Now, Now.AddHours(2), 2m);
        queries
            .Setup(q => q.SearchAsync(It.IsAny<StaySearchCriteria>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StaySearchResult([item], 41));

        var page = await SearchAsync(new StayHistoryQuery(Page: 2, PageSize: 20));

        Assert.Same(item, Assert.Single(page.Items));
        Assert.Equal(2, page.Page);
        Assert.Equal(20, page.PageSize);
        Assert.Equal(41, page.TotalCount);
        Assert.Equal(3, page.TotalPages);
        Assert.Equal("EUR", page.Currency);
    }

    public static TheoryData<StayHistoryQuery, string> InvalidQueries => new()
    {
        { new StayHistoryQuery(Page: 0), "page" },
        { new StayHistoryQuery(Page: -1), "page" },
        { new StayHistoryQuery(PageSize: 0), "page size" },
        { new StayHistoryQuery(PageSize: MaxPageSize + 1), "between 1 and 100" },
        { new StayHistoryQuery(Page: int.MaxValue, PageSize: MaxPageSize), "too large" },
        { new StayHistoryQuery(From: Now, To: Now.AddSeconds(-1)), "'from'" },
        { new StayHistoryQuery(Status: (StayStatus)99), "status" },
        { new StayHistoryQuery(SortBy: (StaySortField)99), "sort field" },
        { new StayHistoryQuery(SortDirection: (SortDirection)99), "sort direction" },
        { new StayHistoryQuery(LicensePlate: "ABCDEFGHIJKLM"), "at most 12" },
    };

    [Theory]
    [MemberData(nameof(InvalidQueries))]
    public async Task SearchAsync_InvalidQuery_ThrowsAndDoesNotTouchTheDatabase(StayHistoryQuery query, string expectedText)
    {
        var exception = await Assert.ThrowsAsync<InvalidStayQueryException>(() => SearchAsync(query));

        Assert.Equal(ErrorCodes.InvalidStayQuery, exception.ErrorCode);
        Assert.Contains(expectedText, exception.Message);
        queries.Verify(
            q => q.SearchAsync(It.IsAny<StaySearchCriteria>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchAsync_FromEqualToTo_IsAccepted()
    {
        await SearchAsync(new StayHistoryQuery(From: Now, To: Now));

        Assert.Equal(Now, searched!.From);
        Assert.Equal(Now, searched.To);
    }
}
