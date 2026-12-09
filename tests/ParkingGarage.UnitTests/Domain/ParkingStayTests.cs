using ParkingGarage.Domain;

namespace ParkingGarage.UnitTests.Domain;

public class ParkingStayTests
{
    private static readonly DateTimeOffset EnteredAt = new(2026, 12, 9, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Start_CreatesAnOpenStay()
    {
        var stay = ParkingStay.Start("AB123C", EnteredAt);

        Assert.NotEqual(Guid.Empty, stay.Id);
        Assert.Equal("AB123C", stay.LicensePlate);
        Assert.Equal(EnteredAt, stay.EnteredAt);
        Assert.True(stay.IsInside);
        Assert.Null(stay.LeftAt);
        Assert.Null(stay.Fee);
    }

    [Fact]
    public void Start_ConvertsTheEntryTimeToUtc()
    {
        var localTime = new DateTimeOffset(2026, 12, 9, 9, 0, 0, TimeSpan.FromHours(1));

        var stay = ParkingStay.Start("AB123C", localTime);

        Assert.Equal(TimeSpan.Zero, stay.EnteredAt.Offset);
        Assert.Equal(localTime, stay.EnteredAt);
    }

    [Fact]
    public void Finish_RecordsTimeAndFee()
    {
        var stay = ParkingStay.Start("AB123C", EnteredAt);
        var leftAt = EnteredAt.AddHours(2);

        stay.Finish(leftAt, 4m);

        Assert.False(stay.IsInside);
        Assert.Equal(leftAt, stay.LeftAt);
        Assert.Equal(4m, stay.Fee);
    }

    [Fact]
    public void Finish_AtTheMomentOfEntry_IsAllowed()
    {
        var stay = ParkingStay.Start("AB123C", EnteredAt);

        stay.Finish(EnteredAt, 0m);

        Assert.Equal(EnteredAt, stay.LeftAt);
    }

    [Fact]
    public void Finish_ConvertsTheTimeToUtc()
    {
        var stay = ParkingStay.Start("AB123C", EnteredAt);
        var leftAt = new DateTimeOffset(2026, 12, 9, 11, 0, 0, TimeSpan.FromHours(1));

        stay.Finish(leftAt, 2m);

        Assert.Equal(TimeSpan.Zero, stay.LeftAt!.Value.Offset);
    }

    [Fact]
    public void Finish_Twice_Throws()
    {
        var stay = ParkingStay.Start("AB123C", EnteredAt);
        stay.Finish(EnteredAt.AddHours(1), 2m);

        Assert.Throws<InvalidOperationException>(() => stay.Finish(EnteredAt.AddHours(2), 4m));
    }

    [Fact]
    public void Finish_BeforeEntry_Throws()
    {
        var stay = ParkingStay.Start("AB123C", EnteredAt);

        Assert.Throws<ArgumentOutOfRangeException>(() => stay.Finish(EnteredAt.AddMinutes(-1), 0m));
    }

    [Fact]
    public void Finish_NegativeFee_Throws()
    {
        var stay = ParkingStay.Start("AB123C", EnteredAt);

        Assert.Throws<ArgumentOutOfRangeException>(() => stay.Finish(EnteredAt.AddHours(1), -1m));
    }
}
