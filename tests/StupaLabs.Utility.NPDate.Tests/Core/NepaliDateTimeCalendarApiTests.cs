using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate.Tests.Core;

public sealed class NepaliDateTimeCalendarApiTests
{
    [Theory]
    [InlineData(2083, 1, 31)]
    [InlineData(2083, 2, 31)]
    [InlineData(2083, 8, 29)]
    [InlineData(2087, 12, 30)]
    public void DaysInMonth_ReturnsExpectedLength(int year, int month, int expected)
        => Assert.Equal(expected, NepaliDateTime.DaysInMonth(year, month));

    [Fact]
    public void DaysInMonth_ThrowsForInvalidYearOrMonth()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.DaysInMonth(2083, 13));
        Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.DaysInMonth(368, 1));
    }

    [Fact]
    public void InstanceDaysInMonth_ReturnsLength()
    {
        var date = new NepaliDateTime(2083, 2, 5);
        Assert.Equal(31, date.MonthLength);
    }

    [Fact]
    public void DaysInMonth_Static_MatchesDateTimeConvention()
        => Assert.Equal(BsLookupTable.GetMonthLength(2083, 2), NepaliDateTime.DaysInMonth(2083, 2));

    [Fact]
    public void MonthLength_Instance_MatchesStatic()
    {
        var date = new NepaliDateTime(2083, 2, 5);
        Assert.Equal(date.MonthLength, NepaliDateTime.DaysInMonth(date.Year, date.Month));
    }

    [Fact]
    public void LastDayOfMonth_ReturnsLastDayAtMidnight()
    {
        var date = new NepaliDateTime(2083, 2, 5, 14, 30, 15);
        Assert.Equal(new NepaliDateTime(2083, 2, 31), date.LastDayOfMonth);
        Assert.Equal(TimeSpan.Zero, date.LastDayOfMonth.TimeOfDay);
    }

    [Theory]
    [InlineData(2083, 1, 1, true)]
    [InlineData(2083, 1, 31, true)]
    [InlineData(2083, 1, 32, false)]
    [InlineData(2083, 2, 32, false)]
    [InlineData(2083, 0, 1, false)]
    [InlineData(2083, 13, 1, false)]
    [InlineData(2083, 1, 0, false)]
    [InlineData(368, 1, 1, false)]
    [InlineData(369, 1, 1, true)]
    [InlineData(3069, 12, 30, true)]
    [InlineData(3070, 1, 1, false)]
    public void IsValid_HandlesSupportedAndInvalidComponents(int year, int month, int day, bool expected)
        => Assert.Equal(expected, NepaliDateTime.IsValid(year, month, day));

    [Fact]
    public void Date_StripsTimeOfDay()
    {
        var value = new NepaliDateTime(2083, 8, 9, 14, 30, 15, 500);
        Assert.Equal(new NepaliDateTime(2083, 8, 9), value.Date);
        Assert.Equal(0, value.Date.Ticks % TimeSpan.TicksPerDay);
    }

    [Fact]
    public void Subtraction_ReturnsSignedTimeSpan()
    {
        var first = new NepaliDateTime(2083, 8, 10);
        var previous = new NepaliDateTime(2083, 8, 9);
        Assert.Equal(TimeSpan.FromDays(1), first - previous);
        Assert.Equal(-TimeSpan.FromDays(1), previous - first);
        Assert.Equal(TimeSpan.Zero, first - first);
        Assert.Equal(TimeSpan.FromDays(1), new NepaliDateTime(2084, 1, 1) - new NepaliDateTime(2083, 12, 30));
    }

    [Fact]
    public void TimeSpanOperators_AddAndSubtractWithinRange()
    {
        var start = new NepaliDateTime(2083, 8, 9);
        Assert.Equal(new NepaliDateTime(2083, 8, 12), start + TimeSpan.FromDays(3));
        Assert.Equal(start, (start + TimeSpan.FromDays(3)) - TimeSpan.FromDays(3));
    }

    [Fact]
    public void TimeSpanOperators_ThrowOutsideSupportedRange()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.MinValue - TimeSpan.FromDays(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.MaxValue + TimeSpan.FromDays(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.MinValue - TimeSpan.MinValue);
    }

    [Theory]
    [InlineData(null, null, 0)]
    [InlineData(null, "2083-08-09", -1)]
    [InlineData("2083-08-09", null, 1)]
    [InlineData("2083-08-09", "2083-08-10", -1)]
    public void Compare_HandlesNullableValues(string? leftText, string? rightText, int expectedSign)
    {
        NepaliDateTime? left = leftText is null ? null : NepaliDateTime.Parse(leftText);
        NepaliDateTime? right = rightText is null ? null : NepaliDateTime.Parse(rightText);
        Assert.Equal(expectedSign, Math.Sign(NepaliDateTime.Compare(left, right)));
    }

    [Fact]
    public void GetDaysInMonth_EnumeratesEveryMidnightInOrder()
    {
        var days = NepaliDateTime.GetDaysInMonth(2083, 2).ToList();
        Assert.Equal(31, days.Count);
        Assert.Equal(new NepaliDateTime(2083, 2, 1), days[0]);
        Assert.Equal(new NepaliDateTime(2083, 2, 31), days[^1]);
        Assert.All(days, day => Assert.Equal(TimeSpan.Zero, day.TimeOfDay));
    }

    [Fact]
    public void GetDaysInMonth_ThrowsForInvalidMonth()
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.GetDaysInMonth(2083, 13).ToList());
}
