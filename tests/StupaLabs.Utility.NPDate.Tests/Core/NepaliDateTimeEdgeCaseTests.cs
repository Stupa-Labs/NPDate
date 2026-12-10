using System.Text.Json;
using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Core;

[Trait("Category", "Regression")]
public sealed class NepaliDateTimeEdgeCaseTests
{
    [Fact]
    public void MinValue_RoundTripsThroughDateTime()
    {
        Assert.Equal(NepaliDateTime.MinValue, NepaliDateTime.FromAdDate(NepaliDateTime.MinValue.ToAdDate()));
        Assert.Equal(NepaliDateTime.MinValue, NepaliDateTime.FromDateTime(NepaliDateTime.MinValue.ToDateTime()));
    }

    [Fact]
    public void MaxValue_RoundTripsThroughDateTime()
    {
        Assert.Equal(NepaliDateTime.MaxValue.ToAdDate(), NepaliDateTime.FromAdDate(NepaliDateTime.MaxValue.ToAdDate()).ToAdDate());
        Assert.Equal(NepaliDateTime.MaxValue, NepaliDateTime.FromDateTime(NepaliDateTime.MaxValue.ToDateTime()));
    }

    [Fact]
    public void MinValue_AddTicksNegativeOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.MinValue.AddTicks(-1));

    [Fact]
    public void MaxValue_AddTicksPositiveOne_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.MaxValue.AddTicks(1));

    [Fact]
    public void AddTicks_OneTick_PreservesSubMillisecondPrecision()
    {
        var value = new NepaliDateTime(2083, 1, 1).AddTicks(1);
        Assert.Equal(1L, value.TimeOfDay.Ticks);
        Assert.Equal(new NepaliDateTime(2083, 1, 1).BsDayNumber * TimeSpan.TicksPerDay + 1, value.Ticks);
    }

    [Fact]
    public void AddTicks_CrossesMidnightForward()
    {
        var value = new NepaliDateTime(2083, 1, 1, 23, 59, 59, 999)
            .AddTicks(TimeSpan.TicksPerMillisecond);
        Assert.Equal(new NepaliDateTime(2083, 1, 2), value);
    }

    [Fact]
    public void AddTicks_OneTickAfterLastMillisecond_RemainsOnDate()
    {
        var input = new NepaliDateTime(2083, 1, 1, 23, 59, 59, 999);
        var value = input.AddTicks(1);
        Assert.Equal(input.Day, value.Day);
        Assert.Equal(input.TimeOfDay.Ticks + 1, value.TimeOfDay.Ticks);
    }

    [Fact]
    public void AddTicks_CrossesMidnightBackward()
    {
        var value = new NepaliDateTime(2083, 1, 2).AddTicks(-1);
        Assert.Equal(1, value.Day);
        Assert.Equal(TimeSpan.TicksPerDay - 1, value.TimeOfDay.Ticks);
    }

    [Fact]
    public void AddTicks_ExactNegativeDay_PreservesTime()
    {
        var input = new NepaliDateTime(2083, 1, 2, 12, 30, 10);
        var value = input.AddTicks(-TimeSpan.TicksPerDay);
        Assert.Equal(1, value.Day);
        Assert.Equal(input.TimeOfDay, value.TimeOfDay);
    }

    [Fact]
    public void AddDays_Zero_ReturnsSameValue()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input, input.AddDays(0));
    }

    [Fact]
    public void AddDays_PreservesTimeOfDay()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input.TimeOfDay, input.AddDays(1).TimeOfDay);
    }

    [Fact]
    public void AddMonths_Zero_ReturnsSameValue()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input, input.AddMonths(0));
    }

    [Fact]
    public void AddMonths_PreservesTimeOfDay()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input.TimeOfDay, input.AddMonths(1).TimeOfDay);
    }

    [Fact]
    public void AddMonths_ClampsToTargetMonthLength()
    {
        for (int month = 1; month <= 12; month++)
        {
            int year = month == 12 ? 2082 : 2083;
            int nextYear = month == 12 ? year + 1 : year;
            int nextMonth = month == 12 ? 1 : month + 1;
            int sourceLength = BsLookupTable.GetMonthLength(year, month);
            int targetLength = BsLookupTable.GetMonthLength(nextYear, nextMonth);
            if (sourceLength <= targetLength) continue;

            var value = new NepaliDateTime(year, month, sourceLength).AddMonths(1);
            Assert.Equal(nextYear, value.Year);
            Assert.Equal(nextMonth, value.Month);
            Assert.Equal(targetLength, value.Day);
            return;
        }

        Assert.Fail("No adjacent month with a shorter target was found in the test year.");
    }

    [Fact]
    public void AddYears_Zero_ReturnsSameValue()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input, input.AddYears(0));
    }

    [Fact]
    public void AddYears_PreservesTimeOfDay()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input.TimeOfDay, input.AddYears(1).TimeOfDay);
    }

    [Fact]
    public void AddYears_IntegerOverflow_Throws()
        => Assert.Throws<OverflowException>(() => new NepaliDateTime(2083, 1, 1).AddYears(int.MaxValue));

    [Fact]
    public void Equality_IncludesTimeOfDay()
    {
        var date = new NepaliDateTime(2083, 1, 1);
        Assert.NotEqual(date, date.AddTicks(1));
    }

    [Fact]
    public void Comparison_OrdersByTimeWithinDay()
    {
        var first = new NepaliDateTime(2083, 1, 1);
        Assert.True(first < first.AddTicks(1));
        Assert.True(first.AddTicks(1) > first);
    }

    [Fact]
    public void Comparison_OrdersByDateBeforeTime()
    {
        var first = new NepaliDateTime(2083, 1, 1, 23, 59, 59);
        var second = new NepaliDateTime(2083, 1, 2);
        Assert.True(first < second);
    }

    [Fact]
    public void ToDateTime_KindIsUnspecified()
        => Assert.Equal(DateTimeKind.Unspecified, new NepaliDateTime(2083, 1, 1).ToDateTime().Kind);

    [Fact]
    public void FromDateTime_UtcKindPreservesWallClockFields()
    {
        var input = new DateTime(2026, 4, 14, 7, 8, 9, DateTimeKind.Utc);
        var result = NepaliDateTime.FromDateTime(input).ToDateTime();
        Assert.Equal(DateTimeKind.Unspecified, result.Kind);
        Assert.Equal(input.Ticks, result.Ticks);
    }

    [Fact]
    public void TryFormat_ExactBuffer_Succeeds()
    {
        var input = new NepaliDateTime(2083, 1, 1);
        Span<char> buffer = stackalloc char[10];
        Assert.True(input.TryFormat(buffer, out int written, "yyyy-MM-dd"));
        Assert.Equal(10, written);
        Assert.Equal("2083-01-01", new string(buffer));
    }

    [Fact]
    public void TryFormat_ShortBuffer_ReturnsFalse()
    {
        var input = new NepaliDateTime(2083, 1, 1);
        Span<char> buffer = stackalloc char[9];
        Assert.False(input.TryFormat(buffer, out int written, "yyyy-MM-dd"));
        Assert.Equal(0, written);
    }

    [Fact]
    public void Parse_FormatRoundTrip_PreservesMilliseconds()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input, NepaliDateTime.Parse(input.ToString("yyyy-MM-dd HH:mm:ss.fff")));
    }

    [Fact]
    public void JsonRoundTrip_PreservesMilliseconds()
    {
        var input = new NepaliDateTime(2083, 8, 9, 14, 35, 22, 123);
        Assert.Equal(input, JsonSerializer.Deserialize<NepaliDateTime>(JsonSerializer.Serialize(input)));
    }

    [Fact]
    public void BsDayNumber_IncreasesByOneAcrossAdjacentDates()
    {
        var first = new NepaliDateTime(2083, 8, 9);
        Assert.Equal(first.BsDayNumber + 1, first.AddDays(1).BsDayNumber);
    }
}
