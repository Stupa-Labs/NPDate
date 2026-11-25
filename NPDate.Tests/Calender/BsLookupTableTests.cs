using StupaLabs.Utility.NPDate.Calendar;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

public class BsLookupTableTests
{
    // ─────────────────────────────────────────────────────────────
    //  Table metadata
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void TotalBsYears_Is2701()
        => Assert.Equal(2701, BsLookupTable.TotalBsYears);

    [Fact]
    public void TotalDays_IsInPlausibleRange()
    {
        // 2701 years × 365.25 ≈ 986,590; allow ±2700 for leap-year spread.
        Assert.InRange(BsLookupTable.TotalDays, 986_000, 988_000);
    }

    [Fact]
    public void TableStartAdDayNumber_MatchesBsMonthBuilder()
    {
        var expected = BsMonthBuilder.GetMonthStart(369, 1).DayNumber;
        Assert.Equal(expected, BsLookupTable.TableStartAdDayNumber);
    }

    // ─────────────────────────────────────────────────────────────
    //  Boundary days
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void DayZero_IsBs369_01_01()
    {
        BsLookupTable.GetYearMonthDay(0, out int y, out int m, out int d);
        Assert.Equal(369, y);
        Assert.Equal(1, m);
        Assert.Equal(1, d);
    }

    [Fact]
    public void LastDay_IsLastOfBs3069()
    {
        BsLookupTable.GetYearMonthDay(BsLookupTable.TotalDays - 1,
            out int y, out int m, out int d);
        Assert.Equal(3069, y);
        Assert.Equal(12, m);
        Assert.InRange(d, 29, 32);
    }

    // ─────────────────────────────────────────────────────────────
    //  Consistency with BsMonthBuilder for BS 2078–2082
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2078)]
    [InlineData(2079)]
    [InlineData(2080)]
    [InlineData(2081)]
    [InlineData(2082)]
    public void EveryDayInYear_MatchesBsMonthBuilder(int bsYear)
    {
        var starts = BsMonthBuilder.ComputeMonthStarts(bsYear);
        int yearStartBsDay = BsLookupTable.GetYearStartDayNumber(bsYear);

        for (int m = 0; m < 12; m++)
        {
            int monthLen = starts[m + 1].DayNumber - starts[m].DayNumber;
            for (int d = 1; d <= monthLen; d++)
            {
                int bsDayNumber = yearStartBsDay + (starts[m].DayNumber - starts[0].DayNumber) + (d - 1);
                BsLookupTable.GetYearMonthDay(bsDayNumber, out int y, out int mo, out int dy);
                Assert.Equal(bsYear, y);
                Assert.Equal(m + 1, mo);
                Assert.Equal(d, dy);
            }
        }
    }

    [Theory]
    [InlineData(2082, 1)]
    [InlineData(2082, 2)]
    [InlineData(2080, 10)]
    [InlineData(2081, 12)]
    public void GetMonthStartDayNumber_MatchesBsMonthBuilder(int bsYear, int bsMonth)
    {
        var start = BsMonthBuilder.GetMonthStart(bsYear, bsMonth);
        int bsDayNumber = BsLookupTable.GetMonthStartDayNumber(bsYear, bsMonth);
        BsLookupTable.GetYearMonthDay(bsDayNumber, out int y, out int m, out int d);
        Assert.Equal(bsYear, y);
        Assert.Equal(bsMonth, m);
        Assert.Equal(1, d);
        Assert.Equal(start.DayNumber, BsLookupTable.ToAdDayNumber(bsDayNumber));
    }

    // ─────────────────────────────────────────────────────────────
    //  Verified calendar anchors — the same 36 rows as BsMonthBuilderTests
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2082, 1, 2025, 4, 14)]
    [InlineData(2082, 2, 2025, 5, 15)]
    [InlineData(2082, 3, 2025, 6, 15)]
    [InlineData(2082, 4, 2025, 7, 16)]
    [InlineData(2081, 1, 2024, 4, 13)]
    [InlineData(2081, 2, 2024, 5, 14)]
    [InlineData(2080, 10, 2024, 1, 15)]
    [InlineData(2078, 1, 2021, 4, 14)]
    public void ToAdDayNumber_MatchesDateOnlyDayNumber(
        int bsYear, int bsMonth, int adYear, int adMonth, int adDay)
    {
        var expected = new DateOnly(adYear, adMonth, adDay).DayNumber;
        int bsDayNumber = BsLookupTable.GetMonthStartDayNumber(bsYear, bsMonth);
        Assert.Equal(expected, BsLookupTable.ToAdDayNumber(bsDayNumber));
    }

    // ─────────────────────────────────────────────────────────────
    //  Round trips across the whole table
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void AdDayNumber_RoundTrip_On1000RandomDays()
    {
        var rng = new Random(42);
        for (int i = 0; i < 1000; i++)
        {
            int adDayNumber = rng.Next(BsLookupTable.TableStartAdDayNumber,
                                       BsLookupTable.TableEndAdDayNumber + 1);
            int bsDayNumber = BsLookupTable.FromAdDayNumber(adDayNumber);
            Assert.Equal(adDayNumber, BsLookupTable.ToAdDayNumber(bsDayNumber));
        }
    }

    [Fact]
    public void EveryMonthStart_YieldsDayOne()
    {
        // Spot-check 50 random months across the whole 2,700-year range
        var rng = new Random(7);
        for (int i = 0; i < 50; i++)
        {
            int year = rng.Next(BsLookupTable.MinBsYear, BsLookupTable.MaxBsYear + 1);
            int month = rng.Next(1, 13);
            int bsDayNumber = BsLookupTable.GetMonthStartDayNumber(year, month);
            BsLookupTable.GetYearMonthDay(bsDayNumber, out int y, out int m, out int d);
            Assert.Equal(year, y);
            Assert.Equal(month, m);
            Assert.Equal(1, d);
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  Validation
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void NegativeBsDayNumber_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() =>
            BsLookupTable.GetYearMonthDay(-1, out _, out _, out _));

    [Fact]
    public void BsDayNumberAtTotalDays_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() =>
            BsLookupTable.GetYearMonthDay(BsLookupTable.TotalDays, out _, out _, out _));

    [Theory]
    [InlineData(368)]
    [InlineData(3070)]
    public void InvalidYear_Throws(int bsYear)
        => Assert.Throws<ArgumentOutOfRangeException>(() =>
            BsLookupTable.GetMonthStartDayNumber(bsYear, 1));

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void InvalidMonth_Throws(int bsMonth)
        => Assert.Throws<ArgumentOutOfRangeException>(() =>
            BsLookupTable.GetMonthStartDayNumber(2082, bsMonth));
}