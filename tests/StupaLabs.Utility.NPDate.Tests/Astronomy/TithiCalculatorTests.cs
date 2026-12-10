using StupaLabs.Utility.NPDate.Astronomy;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Astronomy;

[Trait("Category", "Astronomy")]
public class TithiCalculatorTests
{
    // ─────────────────────────────────────────────────────────────
    //  Eclipse anchors — NASA GSFC published times for greatest
    //  eclipse. At new moon, elongation = 0°; at full moon, 180°.
    //  These are independent astronomical events — the strongest
    //  possible validation.
    // ─────────────────────────────────────────────────────────────

    // Total solar eclipse 2024-04-08, greatest 18:17 UTC
    [Fact]
    public void TotalSolarEclipse_2024_04_08_IsNearNewMoon()
    {
        var jd = JulianDay.FromDateTime(new DateTime(2024, 4, 8, 18, 17, 0, DateTimeKind.Utc));
        double elong = TithiCalculator.Elongation(jd);
        // distance from 0° accounting for wrap at 360°
        double distFromNewMoon = Math.Min(elong, 360.0 - elong);
        Assert.InRange(distFromNewMoon, 0.0, 0.5);
    }

    // Partial lunar eclipse 2024-09-18, greatest 02:44 UTC
    [Fact]
    public void PartialLunarEclipse_2024_09_18_IsNearFullMoon()
    {
        var jd = JulianDay.FromDateTime(new DateTime(2024, 9, 18, 2, 44, 0, DateTimeKind.Utc));
        double elong = TithiCalculator.Elongation(jd);
        Assert.InRange(Math.Abs(elong - 180.0), 0.0, 0.5);
    }

    // Annular solar eclipse 2024-10-02, greatest 18:45 UTC
    [Fact]
    public void AnnularSolarEclipse_2024_10_02_IsNearNewMoon()
    {
        var jd = JulianDay.FromDateTime(new DateTime(2024, 10, 2, 18, 45, 0, DateTimeKind.Utc));
        double elong = TithiCalculator.Elongation(jd);
        double distFromNewMoon = Math.Min(elong, 360.0 - elong);
        Assert.InRange(distFromNewMoon, 0.0, 0.5);
    }

    // Total lunar eclipse 2025-03-14, greatest 06:58 UTC
    [Fact]
    public void TotalLunarEclipse_2025_03_14_IsNearFullMoon()
    {
        var jd = JulianDay.FromDateTime(new DateTime(2025, 3, 14, 6, 58, 0, DateTimeKind.Utc));
        double elong = TithiCalculator.Elongation(jd);
        Assert.InRange(Math.Abs(elong - 180.0), 0.0, 0.5);
    }

    // Partial solar eclipse 2025-03-29, greatest 10:47 UTC
    [Fact]
    public void PartialSolarEclipse_2025_03_29_IsNearNewMoon()
    {
        var jd = JulianDay.FromDateTime(new DateTime(2025, 3, 29, 10, 47, 0, DateTimeKind.Utc));
        double elong = TithiCalculator.Elongation(jd);
        Assert.InRange(elong, 359.5, 360.0);
    }

    // Partial lunar eclipse 2025-09-07, greatest 18:11 UTC
    [Fact]
    public void PartialLunarEclipse_2025_09_07_IsNearFullMoon()
    {
        var jd = JulianDay.FromDateTime(new DateTime(2025, 9, 7, 18, 11, 0, DateTimeKind.Utc));
        double elong = TithiCalculator.Elongation(jd);
        Assert.InRange(Math.Abs(elong - 180.0), 0.0, 0.5);
    }

    // ─────────────────────────────────────────────────────────────
    //  Tithi transitions across an eclipse — verifies both 30/1
    //  and 15 boundaries
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Tithi_WrapsAcrossNewMoon()
    {
        var before = JulianDay.FromDateTime(new DateTime(2024, 4, 8, 12, 0, 0, DateTimeKind.Utc));
        var after = JulianDay.FromDateTime(new DateTime(2024, 4, 8, 23, 0, 0, DateTimeKind.Utc));

        int t1 = TithiCalculator.TithiNumber(before);
        int t2 = TithiCalculator.TithiNumber(after);

        // Before new moon (elongation ~358°) → tithi 30 (Amavasya)
        // After new moon (elongation ~5°) → tithi 1 (Pratipada)
        Assert.Equal(30, t1);
        Assert.Equal(1, t2);
    }

    [Fact]
    public void Tithi_WrapsAcrossFullMoon()
    {
        var before = JulianDay.FromDateTime(new DateTime(2025, 3, 14, 0, 0, 0, DateTimeKind.Utc));
        var after = JulianDay.FromDateTime(new DateTime(2025, 3, 14, 12, 0, 0, DateTimeKind.Utc));

        int t1 = TithiCalculator.TithiNumber(before);
        int t2 = TithiCalculator.TithiNumber(after);

        // Before full moon (elongation ~178°) → tithi 15 (Purnima)
        // After full moon  (elongation ~182°) → tithi 16 (Krishna Pratipada)
        Assert.Equal(15, t1);
        Assert.Equal(16, t2);
    }

    // ─────────────────────────────────────────────────────────────
    //  Range — tithi is always 1..30
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void TithiNumber_AlwaysInRange_OverTwoYears()
    {
        var start = JulianDay.FromDateOnly(new DateOnly(2024, 1, 1));
        for (int d = 0; d < 730; d++)
        {
            int t = TithiCalculator.TithiNumber(start + d);
            Assert.InRange(t, 1, 30);
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  Consecutive-day tithi monotonicity — each day the tithi
    //  either stays the same or advances by 1–2. Never decreases
    //  (except at the 30 → 1 wrap).
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Tithi_ProgressesMonotonically_WithMonthlyWrap()
    {
        var start = JulianDay.FromDateOnly(new DateOnly(2024, 1, 1));
        int prev = TithiCalculator.TithiNumber(start);

        for (int d = 1; d < 365; d++)
        {
            int cur = TithiCalculator.TithiNumber(start + d);
            int delta = cur - prev;
            if (delta < -20) delta += 30;  // wrap 30→1
            Assert.InRange(delta, 0, 2);   // tithi advances by 0–2 per day
            prev = cur;
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  Name / Paksha
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(1, "Pratipada", "Shukla")]
    [InlineData(15, "Purnima", "Shukla")]
    [InlineData(16, "Pratipada", "Krishna")]
    [InlineData(30, "Amavasya", "Krishna")]
    public void NameAndPaksha_MatchExpected(int tithi, string expectedName, string expectedPaksha)
    {
        Assert.Equal(expectedName, TithiCalculator.Name(tithi));
        Assert.Equal(expectedPaksha, TithiCalculator.Paksha(tithi));
    }

    [Fact]
    public void NepaliNames_AreDistinct()
    {
        Assert.Equal("पूर्णिमा", TithiCalculator.Name(15, nepali: true));
        Assert.Equal("औंसी", TithiCalculator.Name(30, nepali: true));
        Assert.Equal("प्रतिपदा", TithiCalculator.Name(1, nepali: true));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    [InlineData(-1)]
    public void Name_OutOfRange_Throws(int tithi)
        => Assert.Throws<ArgumentOutOfRangeException>(() => TithiCalculator.Name(tithi));

    // ─────────────────────────────────────────────────────────────
    //  Sunrise rule — the tithi reported by a panchanga
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void TithiAtSunrise_On2025_04_14_IsAValidTithi()
    {
        var jd = JulianDay.FromDateOnly(new DateOnly(2025, 4, 14));
        int tithi = TithiCalculator.TithiAtSunrise(jd);
        Assert.InRange(tithi, 1, 30);
    }

    // ─────────────────────────────────────────────────────────────
    //  Convenience on NepaliDateTime
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void NepaliDateTime_GetTithiAtSunrise_ReturnsValid()
    {
        var dt = new NepaliDateTime(2082, 1, 1);
        int t = dt.GetTithiAtSunrise();
        Assert.InRange(t, 1, 30);
    }

    [Fact]
    public void IsPurnima_And_IsAmavasya_AreMutuallyExclusive()
    {
        // No date is both Purnima and Amavasya
        var dt = new NepaliDateTime(2082, 1, 1);
        Assert.False(dt.IsPurnima && dt.IsAmavasya);
    }
}
