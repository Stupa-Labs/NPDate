using StupaLabs.Utility.NPDate.Astronomy;
using StupaLabs.Utility.NPDate.Calendar;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

[Trait("Category", "TimeZone")]
public class NepalTimeTests
{
    [Fact]
    public void Offset_Is5h45m()
    {
        double hours = NepalTime.OffsetDays * 24.0;
        Assert.Equal(5.75, hours, 9);
    }

    [Fact]
    public void UtcLateEvening_BecomesNextNepalDay()
    {
        // 2025-04-13 21:30 UTC = 2025-04-14 03:15 NPT
        var utcJd = JulianDay.FromGregorianToJd(2025, 4, 13.0 + 21.5 / 24.0);
        var nepalDate = NepalTime.ToNepalDate(new JulianDay(utcJd));
        Assert.Equal(new DateOnly(2025, 4, 14), nepalDate);
    }

    [Fact]
    public void UtcEarlyMorning_StaysSameNepalDay()
    {
        // 2025-04-14 03:00 UTC = 2025-04-14 08:45 NPT
        var utcJd = JulianDay.FromGregorianToJd(2025, 4, 14.0 + 3.0 / 24.0);
        var nepalDate = NepalTime.ToNepalDate(new JulianDay(utcJd));
        Assert.Equal(new DateOnly(2025, 4, 14), nepalDate);
    }

    [Fact]
    public void RoundTrip_DateOnly()
    {
        var input = new DateOnly(2025, 4, 14);
        var jd = NepalTime.FromNepalDate(input);
        Assert.Equal(input, NepalTime.ToNepalDate(jd));
    }

    [Fact]
    public void RoundTrip_DateTime_ToSecond()
    {
        var input = new DateTime(2025, 4, 14, 9, 3, 27, DateTimeKind.Unspecified);
        var jd = NepalTime.FromNepalDateTime(input);
        Assert.Equal(input, NepalTime.ToNepalDateTime(jd));
    }
}
