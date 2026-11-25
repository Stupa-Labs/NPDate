using StupaLabs.Utility.NPDate.Calendar;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

public class BsMonthBuilderTests
{// ─────────────────────────────────────────────────────────────
 //  Verified month lengths — cross-checked against published
 //  Hamro Patro / Nepal Panchanga Nirnayak Samiti calendar.
 //  Month starts (m01..m12) for each year also verified below.
 // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2078, new[] { 30, 32, 31, 32, 31, 30, 30, 30, 29, 30, 30, 30 })]
    [InlineData(2079, new[] { 31, 31, 31, 32, 31, 30, 30, 30, 29, 30, 30, 30 })]
    [InlineData(2080, new[] { 31, 31, 32, 31, 31, 31, 30, 29, 30, 29, 30, 30 })]
    [InlineData(2081, new[] { 31, 32, 31, 31, 31, 31, 30, 29, 30, 29, 30, 31 })]
    [InlineData(2082, new[] { 31, 31, 31, 32, 31, 30, 30, 30, 29, 30, 30, 30 })]
    public void MonthLengths_MatchReferenceData(int bsYear, int[] expected)
    {
        var actual = BsMonthBuilder.ComputeMonthLengths(bsYear);
        Assert.Equal(expected.Length, actual.Length);
        for (int i = 0; i < 12; i++)
            Assert.True(expected[i] == actual[i],
                $"BS {bsYear} month {i + 1}: expected {expected[i]}, actual {actual[i]}");
    }

    // ─────────────────────────────────────────────────────────────
    //  Year length = sum of month lengths
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2078, 365)]
    [InlineData(2079, 365)]
    [InlineData(2080, 365)]
    [InlineData(2081, 366)]
    [InlineData(2082, 365)]
    public void YearLength_MatchesExpected(int bsYear, int expectedDays)
    {
        Assert.Equal(expectedDays, BsMonthBuilder.GetYearLength(bsYear));
    }

    // ─────────────────────────────────────────────────────────────
    //  Month starts — anchor dates
    // ─────────────────────────────────────────────────────────────
    [Theory]
    // BS 2080 (2023-2024)
    [InlineData(2080, 1, 2023, 4, 14)]
    [InlineData(2080, 2, 2023, 5, 15)]
    [InlineData(2080, 3, 2023, 6, 15)]
    [InlineData(2080, 4, 2023, 7, 17)]
    [InlineData(2080, 5, 2023, 8, 17)]
    [InlineData(2080, 6, 2023, 9, 17)]
    [InlineData(2080, 7, 2023, 10, 18)]
    [InlineData(2080, 8, 2023, 11, 17)]
    [InlineData(2080, 9, 2023, 12, 16)]
    [InlineData(2080, 10, 2024, 1, 15)]
    [InlineData(2080, 11, 2024, 2, 13)]
    [InlineData(2080, 12, 2024, 3, 14)]
    // BS 2081 (2024-2025) — leap year
    [InlineData(2081, 1, 2024, 4, 13)]
    [InlineData(2081, 2, 2024, 5, 14)]
    [InlineData(2081, 3, 2024, 6, 15)]
    [InlineData(2081, 4, 2024, 7, 16)]
    [InlineData(2081, 5, 2024, 8, 16)]
    [InlineData(2081, 6, 2024, 9, 16)]
    [InlineData(2081, 7, 2024, 10, 17)]
    [InlineData(2081, 8, 2024, 11, 16)]
    [InlineData(2081, 9, 2024, 12, 15)]
    [InlineData(2081, 10, 2025, 1, 14)]
    [InlineData(2081, 11, 2025, 2, 12)]
    [InlineData(2081, 12, 2025, 3, 14)]
    // BS 2082 (2025-2026)
    [InlineData(2082, 1, 2025, 4, 14)]
    [InlineData(2082, 2, 2025, 5, 15)]
    [InlineData(2082, 3, 2025, 6, 15)]
    [InlineData(2082, 4, 2025, 7, 16)]
    [InlineData(2082, 5, 2025, 8, 17)]
    [InlineData(2082, 6, 2025, 9, 17)]
    [InlineData(2082, 7, 2025, 10, 17)]
    [InlineData(2082, 8, 2025, 11, 16)]
    [InlineData(2082, 9, 2025, 12, 16)]
    [InlineData(2082, 10, 2026, 1, 14)]
    [InlineData(2082, 11, 2026, 2, 13)]
    [InlineData(2082, 12, 2026, 3, 15)]
    public void MonthStart_MatchesKnownDates(
    int bsYear, int bsMonth, int adYear, int adMonth, int adDay)
    {
        var start = BsMonthBuilder.GetMonthStart(bsYear, bsMonth);
        Assert.Equal(new DateOnly(adYear, adMonth, adDay), start);
    }

    [Fact]
    public void YearStart_2082_Is_2025_04_14()
        => Assert.Equal(new DateOnly(2025, 4, 14), BsMonthBuilder.GetYearStart(2082));

    // ─────────────────────────────────────────────────────────────
    //  Month starts are strictly increasing across the year
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2078)]
    [InlineData(2079)]
    [InlineData(2080)]
    [InlineData(2081)]
    [InlineData(2082)]
    public void MonthStarts_AreStrictlyIncreasing(int bsYear)
    {
        var starts = BsMonthBuilder.ComputeMonthStarts(bsYear);
        for (int i = 1; i < starts.Length; i++)
            Assert.True(starts[i].DayNumber > starts[i - 1].DayNumber,
                $"BS {bsYear}: start[{i}] ≤ start[{i - 1}]");
    }

    // ─────────────────────────────────────────────────────────────
    //  All months have plausible lengths (29–32)
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2078)]
    [InlineData(2079)]
    [InlineData(2080)]
    [InlineData(2081)]
    [InlineData(2082)]
    public void AllMonthLengths_AreInPlausibleRange(int bsYear)
    {
        var lengths = BsMonthBuilder.ComputeMonthLengths(bsYear);
        for (int i = 0; i < 12; i++)
            Assert.InRange(lengths[i], 29, 32);
    }

    // ─────────────────────────────────────────────────────────────
    //  Spot-check across a wider historical range
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void YearStart_2000_Is_1943_04_14()
    {
        // Standard BS epoch anchor: Baishakh 1, 2000 BS = 14 April 1943
        var start = BsMonthBuilder.GetYearStart(2000);
        Assert.Equal(new DateOnly(1943, 4, 14), start);
    }

    [Fact]
    public void YearStart_1975_Is_1918_04_13()
    {
        // Reference from npdatetime development notes
        var start = BsMonthBuilder.GetYearStart(1975);
        Assert.Equal(new DateOnly(1918, 4, 13), start);
    }

    // ─────────────────────────────────────────────────────────────
    //  Year length is always 365 or 366 for every year in a
    //  wide sample (this is the strongest global sanity check)
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(1900)]
    [InlineData(1950)]
    [InlineData(2000)]
    [InlineData(2050)]
    [InlineData(2100)]
    [InlineData(2200)]
    [InlineData(2500)]
    [InlineData(3000)]
    public void YearLength_Always365Or366(int bsYear)
    {
        int days = BsMonthBuilder.GetYearLength(bsYear);
        Assert.True(days == 365 || days == 366,
            $"BS {bsYear} has {days} days — must be 365 or 366.");
    }

    // ─────────────────────────────────────────────────────────────
    //  No Kshaya months in the modern reference range
    //  (Kshaya is extremely rare — if one appears in 2078–2082,
    //  our reference data would already be wrong.)
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2078)]
    [InlineData(2079)]
    [InlineData(2080)]
    [InlineData(2081)]
    [InlineData(2082)]
    public void NoKshayaMonths_InModernRange(int bsYear)
    {
        var lengths = BsMonthBuilder.ComputeMonthLengths(bsYear);
        for (int i = 0; i < 12; i++)
            Assert.True(lengths[i] > 0,
                $"BS {bsYear} month {i + 1} has length 0 (Kshaya) — not expected in modern range.");
    }

    // ─────────────────────────────────────────────────────────────
    //  Validation
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(368)]
    [InlineData(3070)]
    public void InvalidYear_Throws(int bsYear)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => BsMonthBuilder.ComputeMonthLengths(bsYear));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void InvalidMonth_Throws(int bsMonth)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => BsMonthBuilder.GetMonthLength(2082, bsMonth));
    }
}