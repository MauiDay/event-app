using MauiDay.Core.Services;

namespace MauiDay.App.Tests;

public sealed class EventTimeServiceTests
{
    private readonly EventTimeService _service = new();

    [Fact]
    public void OffsetlessWinterTimestampIsInterpretedAsLondonWallClock()
    {
        var result = _service.ParseSessionizeTimestamp(
            "2027-01-29T10:00:00",
            "Europe/London");

        Assert.Equal(new DateTimeOffset(2027, 1, 29, 10, 0, 0, TimeSpan.Zero), result);
    }

    [Fact]
    public void OffsetlessWinterTimestampUsesStandardOffset()
    {
        var result = _service.ParseSessionizeTimestamp(
            "2027-01-29T09:00:00",
            "Europe/London");

        Assert.Equal(TimeSpan.Zero, result.Offset);
    }

    [Fact]
    public void ExplicitOffsetTimestampIsConvertedIntoEventTime()
    {
        var result = _service.ParseSessionizeTimestamp(
            "2027-01-29T09:00:00Z",
            "Europe/London");

        Assert.Equal(9, result.Hour);
        Assert.Equal(TimeSpan.Zero, result.Offset);
    }

    [Fact]
    public void InvalidDaylightSavingTimestampIsRejected()
    {
        Assert.Throws<FormatException>(
            () => _service.ParseSessionizeTimestamp(
                "2027-03-28T01:30:00",
                "Europe/London"));
    }

    [Fact]
    public void DescribeTimeZoneReportsCityAndWinterOffsetOnEventDay()
    {
        var label = _service.DescribeTimeZone(
            "Europe/London",
            new DateOnly(2027, 1, 29),
            "London");

        Assert.Contains("London", label);
        Assert.Contains("UTC+00:00", label);
    }
}
