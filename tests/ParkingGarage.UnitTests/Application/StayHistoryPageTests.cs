using ParkingGarage.Application.Stays;

namespace ParkingGarage.UnitTests.Application;

public class StayHistoryPageTests
{
    [Theory]
    [InlineData(0, 25, 0)]
    [InlineData(1, 25, 1)]
    [InlineData(25, 25, 1)]
    [InlineData(26, 25, 2)]
    [InlineData(132, 25, 6)]
    [InlineData(100, 1, 100)]
    public void TotalPages_RoundsUp(int totalCount, int pageSize, int expectedPages)
    {
        var page = new StayHistoryPage([], 1, pageSize, totalCount, "EUR");

        Assert.Equal(expectedPages, page.TotalPages);
    }

    [Fact]
    public void ParkingTime_CarHasLeft_IsTheTimeBetweenEntryAndExit()
    {
        var enteredAt = new DateTimeOffset(2026, 12, 9, 8, 0, 0, TimeSpan.Zero);

        var item = new StayHistoryItem(Guid.NewGuid(), "AB123C", enteredAt, enteredAt.AddMinutes(145), 4m);

        Assert.Equal(TimeSpan.FromMinutes(145), item.ParkingTime);
    }

    [Fact]
    public void ParkingTime_CarIsInside_IsEmpty()
    {
        var item = new StayHistoryItem(Guid.NewGuid(), "AB123C", DateTimeOffset.UtcNow, null, null);

        Assert.Null(item.ParkingTime);
    }
}
