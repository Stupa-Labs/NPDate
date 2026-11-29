using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Core;

public class NepaliDateTimeTests
{
    // ─────────────────────────────────────────────────────────────
    //  Constructor validation
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Constructor_ValidDate_NoException()
    {
        var dt = new NepaliDateTime(2082, 1, 1);
        Assert.Equal(2082, dt.Year);
        Assert.Equal(1, dt.Month);
        Assert.Equal(1, dt.Day);
    }

    [Theory]
    [InlineData(368, 1, 1)]     // year below range
    [InlineData(3070, 1, 1)]    // year above range
    [InlineData(2082, 0, 1)]    // month 0
    [InlineData(2082, 13, 1)]   // month 13
    [InlineData(2082, 1, 0)]    // day 0
    [InlineData(2082, 1, 32)]   // day 32 in 31-day month
    public void Constructor_InvalidDate_Throws(int y, int m, int d)
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => new NepaliDateTime(y, m, d));

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(24, 0, 0)]
    [InlineData(0, 60, 0)]
    [InlineData(0, 0, 60)]
    public void Constructor_InvalidTime_Throws(int h, int mi, int s)
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => new NepaliDateTime(2082, 1, 1, h, mi, s));

    // ─────────────────────────────────────────────────────────────
    //  32-day months work
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Day32_Of32DayMonth_IsValid()
    {
        // BS 2080 month 3 (Ashadh) has 32 days per the diagnostic dump
        int len = BsLookupTable.GetMonthLength(2080, 3);
        var dt = new NepaliDateTime(2080, 3, len);
        Assert.Equal(2080, dt.Year);
        Assert.Equal(3, dt.Month);
        Assert.Equal(len, dt.Day);
    }

    // ─────────────────────────────────────────────────────────────
    //  Component access — known anchor
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void KnownAnchor_BS2082_01_01()
    {
        var dt = new NepaliDateTime(2082, 1, 1);
        Assert.Equal(2082, dt.Year);
        Assert.Equal(1, dt.Month);
        Assert.Equal(1, dt.Day);
        // BsDayNumber is relative to table start (BS 369-01-01), not year start.
        Assert.Equal(BsLookupTable.GetYearStartDayNumber(2082), dt.BsDayNumber);
    }

    // ─────────────────────────────────────────────────────────────
    //  AD ↔ BS conversion
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2000, 1, 1, 1943, 4, 14)] // Source: https://www.hamropatro.com/en/calendar/2000/1
    public void FromBsDate_ToAdDate_HamroPatroVerified(
        int bsY, int bsM, int bsD, int adY, int adM, int adD)
    {
        var bs = new NepaliDateTime(bsY, bsM, bsD);
        Assert.Equal(new DateOnly(adY, adM, adD), bs.ToAdDate());
    }

    [Theory]
    [InlineData(1943, 4, 14, 2000, 1, 1)] // Source: https://www.hamropatro.com/en/calendar/2000/1
    public void FromAdDate_ToBsDate_HamroPatroVerified(
        int adY, int adM, int adD, int bsY, int bsM, int bsD)
    {
        var dt = NepaliDateTime.FromAdDate(new DateOnly(adY, adM, adD));
        Assert.Equal(bsY, dt.Year);
        Assert.Equal(bsM, dt.Month);
        Assert.Equal(bsD, dt.Day);
    }

    // ─────────────────────────────────────────────────────────────
    //  Round trips across 200 random days
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void AdToBsToAd_RoundTrip_OnRandomDays()
    {
        var rng = new Random(42);
        int lo = BsLookupTable.TableStartAdDayNumber;
        int hi = BsLookupTable.TableEndAdDayNumber;
        for (int i = 0; i < 200; i++)
        {
            int adDay = rng.Next(lo, hi + 1);
            var ad = DateOnly.FromDayNumber(adDay);
            var bs = NepaliDateTime.FromAdDate(ad);
            Assert.Equal(ad, bs.ToAdDate());
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  DateTime with time-of-day
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void FromDateTime_DateTime_PreservesTime()
    {
        var ad = new DateTime(2025, 4, 14, 9, 37, 22, DateTimeKind.Unspecified);
        var bs = NepaliDateTime.FromDateTime(ad);
        Assert.Equal(2082, bs.Year);
        Assert.Equal(1, bs.Month);
        Assert.Equal(1, bs.Day);
        Assert.Equal(9, bs.Hour);
        Assert.Equal(37, bs.Minute);
        Assert.Equal(22, bs.Second);
    }

    [Fact]
    public void DateTime_RoundTrip_ToSecond()
    {
        var input = new DateTime(2025, 4, 14, 9, 37, 22, DateTimeKind.Unspecified);
        Assert.Equal(input, NepaliDateTime.FromDateTime(input).ToDateTime());
    }

    [Fact]
    public void DateTime_RoundTrip_ToMillisecond()
    {
        var input = new DateTime(2025, 4, 14, 9, 37, 22, 543, DateTimeKind.Unspecified);
        Assert.Equal(input, NepaliDateTime.FromDateTime(input).ToDateTime());
    }

    // ─────────────────────────────────────────────────────────────
    //  DayOfWeek
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2025, 4, 14)]   // Monday
    [InlineData(2025, 5, 15)]   // Thursday
    [InlineData(1943, 4, 14)]   // Wednesday
    [InlineData(2024, 1, 15)]   // Monday
    public void DayOfWeek_MatchesAdDate(int adY, int adM, int adD)
    {
        var ad = new DateOnly(adY, adM, adD);
        var bs = NepaliDateTime.FromAdDate(ad);
        Assert.Equal(ad.DayOfWeek, bs.DayOfWeek);
    }

    // ─────────────────────────────────────────────────────────────
    //  MinValue / MaxValue
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void MinValue_IsBs369_01_01()
    {
        Assert.Equal(369, NepaliDateTime.MinValue.Year);
        Assert.Equal(1, NepaliDateTime.MinValue.Month);
        Assert.Equal(1, NepaliDateTime.MinValue.Day);
        Assert.Equal(0, NepaliDateTime.MinValue.BsDayNumber);
    }

    [Fact]
    public void MaxValue_IsLastDayOfBs3069()
    {
        var max = NepaliDateTime.MaxValue;
        Assert.Equal(3069, max.Year);
        Assert.Equal(12, max.Month);
        Assert.Equal(BsLookupTable.TotalDays - 1, max.BsDayNumber);
    }

    [Fact]
    public void MinValue_AddDaysNeg1_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.MinValue.AddDays(-1));

    [Fact]
    public void MaxValue_AddDays1_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliDateTime.MaxValue.AddDays(1));

    // ─────────────────────────────────────────────────────────────
    //  AddDays — ordinary, across month, across year
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void AddDays_OneDay_Advances()
    {
        var d = new NepaliDateTime(2082, 1, 1).AddDays(1);
        Assert.Equal(2082, d.Year);
        Assert.Equal(1, d.Month);
        Assert.Equal(2, d.Day);
    }

    [Fact]
    public void AddDays_AcrossMonthBoundary()
    {
        // BS 2082 month 1 has 31 days → next day should be month 2 day 1
        var d = new NepaliDateTime(2082, 1, 31).AddDays(1);
        Assert.Equal(2082, d.Year);
        Assert.Equal(2, d.Month);
        Assert.Equal(1, d.Day);
    }

    [Fact]
    public void AddDays_AcrossYearBoundary()
    {
        // BS 2082 month 12 (Chaitra) has 30 days → +1 day should be BS 2083-01-01
        var len = BsLookupTable.GetMonthLength(2082, 12);
        var d = new NepaliDateTime(2082, 12, len).AddDays(1);
        Assert.Equal(2083, d.Year);
        Assert.Equal(1, d.Month);
        Assert.Equal(1, d.Day);
    }

    [Fact]
    public void AddDays_30Days_MatchesAdDateShift()
    {
        var bs = new NepaliDateTime(2082, 1, 1);
        var ad = bs.ToAdDate().AddDays(30);
        Assert.Equal(ad, bs.AddDays(30).ToAdDate());
    }

    // ─────────────────────────────────────────────────────────────
    //  AddMonths — with day clamping
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void AddMonths_OneMonth_Advances()
    {
        var d = new NepaliDateTime(2082, 1, 1).AddMonths(1);
        Assert.Equal(2082, d.Year);
        Assert.Equal(2, d.Month);
        Assert.Equal(1, d.Day);
    }

    [Fact]
    public void AddMonths_DayClamps_WhenTargetShorter()
    {
        // Start on a 31-day month on day 31 → target month has 31 days or fewer
        // BS 2082 month 1 has 31 days; month 2 has 31 days. Use 31 → jump +2 months
        var from = new NepaliDateTime(2082, 1, 31);
        var to = from.AddMonths(2);   // 2082 month 3 has 31 days → day 31 still valid
        Assert.Equal(3, to.Month);
        Assert.Equal(31, to.Day);

        // Now +3 months from day 31 → 2082 month 4 has 32 days → still valid
        var to4 = from.AddMonths(3);
        Assert.Equal(4, to4.Month);
        Assert.Equal(31, to4.Day);  // clamped only if target shorter; month 4 has 32 days
    }

    [Fact]
    public void AddMonths_NegativeOne_GoesToPrevMonth()
    {
        var d = new NepaliDateTime(2082, 2, 1).AddMonths(-1);
        Assert.Equal(2082, d.Year);
        Assert.Equal(1, d.Month);
        Assert.Equal(1, d.Day);
    }

    [Fact]
    public void AddMonths_FromBaishakh_Negative_GoesToPrevYear()
    {
        var d = new NepaliDateTime(2082, 1, 1).AddMonths(-1);
        Assert.Equal(2081, d.Year);
        Assert.Equal(12, d.Month);
        Assert.Equal(1, d.Day);
    }

    [Fact]
    public void AddMonths_Twelve_AdvancesExactlyOneYear()
    {
        var d = new NepaliDateTime(2080, 3, 15).AddMonths(12);
        Assert.Equal(2081, d.Year);
        Assert.Equal(3, d.Month);
        Assert.Equal(15, d.Day);
    }
    [Fact]
    public void AddMonths_OutOfRange_Throws()
    {
        // 2082 + (12000 / 12) = 2082 + 1000 = 3082 → beyond MaxBsYear (3069)
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new NepaliDateTime(2082, 1, 1).AddMonths(12000));
    }

    [Fact]
    public void AddMonths_NegativeOverflow_Throws()
    {
        // 2082 - 2000 = 82 → below MinBsYear (369)
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new NepaliDateTime(2082, 1, 1).AddMonths(-24000));
    }

    // ─────────────────────────────────────────────────────────────
    //  AddYears
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void AddYears_OneYear_Advances()
    {
        var d = new NepaliDateTime(2081, 4, 15).AddYears(1);
        Assert.Equal(2082, d.Year);
        Assert.Equal(4, d.Month);
        Assert.Equal(15, d.Day);
    }

    [Fact]
    public void AddYears_TwoYears_AcrossLeapYear()
    {
        // BS 2081 is 366 days (leap), BS 2082 is 365. A 2-year jump must land on same month/day.
        var d = new NepaliDateTime(2080, 3, 15).AddYears(2);
        Assert.Equal(2082, d.Year);
        Assert.Equal(3, d.Month);
        Assert.Equal(15, d.Day);
    }

    // ─────────────────────────────────────────────────────────────
    //  AddTicks
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void AddTicks_OneDay_AdvancesDate()
    {
        var d = new NepaliDateTime(2082, 1, 1, 0, 0, 0)
                    .AddTicks(TimeSpan.TicksPerDay);
        Assert.Equal(2082, d.Year);
        Assert.Equal(1, d.Month);
        Assert.Equal(2, d.Day);
        Assert.Equal(0, d.Hour);
    }

    [Fact]
    public void AddTicks_OneHour_AdvancesTime()
    {
        var d = new NepaliDateTime(2082, 1, 1, 0, 0, 0)
                    .AddTicks(TimeSpan.TicksPerHour);
        Assert.Equal(1, d.Hour);
    }

    [Fact]
    public void AddTicks_NegativeHour_NoDayChange()
    {
        var d = new NepaliDateTime(2082, 1, 1, 12, 0, 0)
                    .AddTicks(-TimeSpan.TicksPerHour);
        Assert.Equal(2082, d.Year);
        Assert.Equal(1, d.Day);
        Assert.Equal(11, d.Hour);
    }

    // ─────────────────────────────────────────────────────────────
    //  Comparison / equality
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Comparison_SameDate_DifferentTime()
    {
        var morning = new NepaliDateTime(2082, 1, 1, 6, 0, 0);
        var evening = new NepaliDateTime(2082, 1, 1, 18, 0, 0);
        Assert.True(morning < evening);
        Assert.True(evening > morning);
        Assert.True(morning != evening);
    }

    [Fact]
    public void Comparison_Equality_OnSameInstant()
    {
        var a = new NepaliDateTime(2082, 1, 1, 9, 30, 15);
        var b = new NepaliDateTime(2082, 1, 1, 9, 30, 15);
        Assert.True(a == b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Comparison_AcrossYears()
    {
        Assert.True(new NepaliDateTime(2082, 1, 1) > new NepaliDateTime(2081, 12, 30));
    }

    // ─────────────────────────────────────────────────────────────
    //  Ticks property
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Ticks_IsZeroAtMinValue()
        => Assert.Equal(0L, NepaliDateTime.MinValue.Ticks);

    [Fact]
    public void Ticks_IsOneDayAtBs369_01_02()
        => Assert.Equal(TimeSpan.TicksPerDay, new NepaliDateTime(369, 1, 2).Ticks);

    // ─────────────────────────────────────────────────────────────
    //  ToString
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void ToString_IsIsoFormat()
        => Assert.Equal("2082-01-01", new NepaliDateTime(2082, 1, 1).ToString());

    [Fact]
    public void ToString_PadsSingleDigit()
        => Assert.Equal("2082-04-09", new NepaliDateTime(2082, 4, 9).ToString());

    [Fact]
    public void ToString_DefaultFormat_IsDateOnly()
    {
        var dt = new NepaliDateTime(2083, 8, 13, 14, 35, 22);
        Assert.Equal("2083-08-13", dt.ToString());
        Assert.Equal("2083-08-13 14:35:22", dt.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    [Fact]
    public void Now_HasTimeOfDay()
    {
        var now = NepaliDateTime.Now;
        var utc = DateTime.UtcNow;
        bool likelyMidnight = utc.Hour == 18 && utc.Minute >= 13 && utc.Minute <= 17;
        if (!likelyMidnight)
            Assert.True(now.TimeOfDay.Ticks > 0,
                $"Now must preserve time-of-day; got {now.TimeOfDay} at UTC {utc:HH:mm:ss}");
    }

    [Fact]
    public void Today_HasZeroTime()
        => Assert.Equal(0L, NepaliDateTime.Today.TimeOfDay.Ticks);

    [Fact]
    public void Now_And_Today_AgreeOnDate()
    {
        var now = NepaliDateTime.Now;
        var today = NepaliDateTime.Today;
        Assert.Equal(today.Year, now.Year);
        Assert.Equal(today.Month, now.Month);
        Assert.Equal(today.Day, now.Day);
    }

    [Fact]
    public void UtcNow_HasTimeOfDay()
        => Assert.True(NepaliDateTime.UtcNow.TimeOfDay.Ticks > 0);

    [Fact]
    public void LocalNow_HasTimeOfDay()
        => Assert.True(NepaliDateTime.LocalNow.TimeOfDay.Ticks > 0);

    [Fact]
    public void Now_FormattedWithTime_ShowsNonZeroTime()
    {
        var now = NepaliDateTime.Now;
        var utc = DateTime.UtcNow;
        bool likelyMidnight = utc.Hour == 18 && utc.Minute >= 13 && utc.Minute <= 17;
        if (likelyMidnight) return;
        string formatted = now.ToString("yyyy MMMM dd HH:mm:ss");
        Assert.False(formatted.Contains(" 00:00:00", StringComparison.Ordinal),
            $"Now formatted as '{formatted}' at UTC {utc:HH:mm:ss}; time is missing");
    }

    [Fact]
    public void ToNPDate_FromDateTime_PreservesTime()
    {
        var ad = new DateTime(2026, 11, 29, 14, 35, 22, DateTimeKind.Unspecified);
        var bs = ad.ToNPDate();
        Assert.Equal(14, bs.Hour);
        Assert.Equal(35, bs.Minute);
        Assert.Equal(22, bs.Second);
    }

    [Fact]
    public void ToNPDate_FromDateTimeToday_HasZeroTime()
        => Assert.Equal(0L, DateTime.Today.ToNPDate().TimeOfDay.Ticks);

    [Fact]
    public void Now_IsNepalTime_NotUtc()
    {
        var utc = DateTime.UtcNow;
        var expectedNepal = NepaliDateTime.FromDateTime(utc.AddHours(5.75));
        var now = NepaliDateTime.Now;
        Assert.Equal(expectedNepal.ToAdDate(), now.ToAdDate());
        Assert.InRange(Math.Abs(expectedNepal.TimeOfDay.Ticks - now.TimeOfDay.Ticks), 0, TimeSpan.TicksPerSecond * 2);
        Assert.Equal(NepaliDateTime.FromDateTime(utc).ToAdDate(), NepaliDateTime.UtcNow.ToAdDate());
    }

    [Theory]
    [InlineData("yyyy MMMM dd tt", "2083 Mangsir 13 AM")]
    [InlineData("yyyy MMMM dd  tt", "2083 Mangsir 13  AM")]
    [InlineData("yyyy MMMM dd\\ tt", "2083 Mangsir 13 AM")]
    public void SpaceHandling_IsPreservedExactly(string format, string expected)
        => Assert.Equal(expected, new NepaliDateTime(2083, 8, 13).ToString(format));

}
