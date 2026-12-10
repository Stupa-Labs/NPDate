using StupaLabs.Utility.NPDate.Astronomy;
using StupaLabs.Utility.NPDate.Calendar;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Astronomy;

[Trait("Category", "Astronomy")]
public class SankrantiCalculatorTests
{
    private static void AssertNear(double expected, double actual, double tol, string? label = null)
        => Assert.True(Math.Abs(expected - actual) <= tol,
            $"{label ?? "Value"} off: expected {expected:R}, actual {actual:R}, diff {Math.Abs(expected - actual):E3}");

    // ─────────────────────────────────────────────────────────────
    //  Ayanamsa
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void LahiriAyanamsa_AtJ2000_IsApproximately_23_853()
    {
        double a = SankrantiCalculator.LahiriAyanamsa(JulianDay.J2000);
        Assert.InRange(a, 23.84, 23.87);
    }

    [Fact]
    public void LahiriAyanamsa_At1900_IsApproximately_22_46()
    {
        var jd = JulianDay.FromDateOnly(new DateOnly(1900, 1, 1));
        double a = SankrantiCalculator.LahiriAyanamsa(jd);
        Assert.InRange(a, 22.42, 22.50);
    }

    [Fact]
    public void LahiriAyanamsa_At2100_IsApproximately_25_25()
    {
        var jd = JulianDay.FromDateOnly(new DateOnly(2100, 1, 1));
        double a = SankrantiCalculator.LahiriAyanamsa(jd);
        Assert.InRange(a, 25.20, 25.30);
    }

    // ─────────────────────────────────────────────────────────────
    //  Sidereal = tropical − ayanamsa
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void SiderealLongitude_IsTropicalMinusAyanamsa()
    {
        var jd = JulianDay.FromDateOnly(new DateOnly(2025, 4, 15));
        double trop = SolarCalculator.TrueLongitude(jd);
        double sid = SankrantiCalculator.SiderealLongitude(jd);
        double ayan = SankrantiCalculator.LahiriAyanamsa(jd);
        AssertNear(SolarCalculator.NormalizeDegrees(trop - ayan), sid, 1e-9);
    }
// ─────────────────────────────────────────────────────────────
//  Meeus Example 27.a — June solstice 1962
//  Reference: JDE = 2437837.39245 = 1962-06-21, 02:42:28 TD
//  Target apparent longitude = 90.0°
// ─────────────────────────────────────────────────────────────
[Fact]
    public void ApparentJuneSolstice_1962_MatchesMeeus()
    {
        var guess = new JulianDay(2437836.5);   // 1962-06-20, 00:00 UT
        var solstice = SankrantiCalculator.FindApparentCrossing(90.0, guess);

        // Our truncated nutation gives ~±1 min; accept ±50 min.
        Assert.InRange(solstice.Value, 2437837.36, 2437837.43);
    }

    // ─────────────────────────────────────────────────────────────
    //  March equinox 1962 — verified against Meeus Table 27.a
    //  Reference: JD ≈ 2437744.60 = 1962-03-21, ~02:30 UT
    //  Target apparent longitude = 0.0°
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void ApparentMarchEquinox_1962_FallsNearKnownDate()
    {
        var guess = new JulianDay(2437744.5);    // 1962-03-20, 00:00 UT
        var equinox = SankrantiCalculator.FindApparentCrossing(0.0, guess);

        Assert.InRange(equinox.Value, 2437744.55, 2437744.65);
    }
    [Fact]
    public void Solver_ConvergesToTargetLongitude()
    {
        var guess = new JulianDay(2437744.5);
        var equinox = SankrantiCalculator.FindApparentCrossing(0.0, guess);
        double finalLon = SolarCalculator.ApparentLongitude(equinox);

        // Should be within 1e-4° of 0° (i.e., either side of the wrap point).
        double distFromZero = Math.Min(finalLon, 360.0 - finalLon);
        Assert.InRange(distFromZero, 0.0, 1e-4);
    }

    // ─────────────────────────────────────────────────────────────
    //  Sidereal solver converges — sanity check with 90°/180°/270°
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(0.0)]
    [InlineData(90.0)]
    [InlineData(180.0)]
    [InlineData(270.0)]
    public void SiderealSolver_ConvergesToTarget(double target)
    {
        var guess = new JulianDay(2460800.0);   // mid-2025
        // land close to right season
        var nearTarget = guess + (target - SankrantiCalculator.SiderealLongitude(guess)) / 0.9856;
        var crossing = SankrantiCalculator.FindSiderealCrossing(target, nearTarget);

        double finalLon = SankrantiCalculator.SiderealLongitude(crossing);
        AssertNear(target, finalLon, 1e-6, $"sidereal {target}°");
    }

    // ─────────────────────────────────────────────────────────────
    //  Mesha Sankranti (Baishakh 1) — real calendar dates
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void MeshaSankranti_BS2082_FallsInMidApril2025()
    {
        var jd = SankrantiCalculator.FindSankranti(0, 2082);
        var date = jd.ToDateOnly();
        Assert.Equal(2025, date.Year);
        Assert.Equal(4, date.Month);
        Assert.InRange(date.Day, 13, 15);   // Baishakh 1, 2082 BS = 2025-04-14
    }



    // ─────────────────────────────────────────────────────────────
    //  Makar Sankranti (Magh 1) — real calendar dates
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void MakarSankranti_BS2080_FallsInMidJanuary2024()
    {
        // Nepal almanac: Makar Sankranti 2024 at 2024-01-15 02:58 NPT.
        // Computed: 2024-01-15 02:43 NPT (≈ 15 min early — within Meeus accuracy).
        var jd = SankrantiCalculator.FindSankranti(9, 2080);
        var date = NepalTime.ToNepalDate(jd);
        Assert.Equal(new DateOnly(2024, 1, 15), date);
    }

    // ─────────────────────────────────────────────────────────────
    //  Tula Sankranti (Kartik 1) — real calendar date
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void TulaSankranti_BS2081_FallsInMidOctober2024()
    {
        var date = SankrantiCalculator.FindSankranti(6, 2081).ToDateOnly();
        Assert.Equal(2024, date.Year);
        Assert.Equal(10, date.Month);
        Assert.Equal(new DateOnly(2024, 10, 17), date);   // Kartik 1, 2081 BS = 2024-10-17
    }

    

    // ─────────────────────────────────────────────────────────────
    //  All 12 signs of BS 2082 land on the correct sidereal longitude
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(0, 0.0)]
    [InlineData(1, 30.0)]
    [InlineData(2, 60.0)]
    [InlineData(3, 90.0)]
    [InlineData(4, 120.0)]
    [InlineData(5, 150.0)]
    [InlineData(6, 180.0)]
    [InlineData(7, 210.0)]
    [InlineData(8, 240.0)]
    [InlineData(9, 270.0)]
    [InlineData(10, 300.0)]
    [InlineData(11, 330.0)]
    public void Sankranti_BS2082_EachSignHasCorrectSiderealLongitude(int sign, double expectedSidereal)
    {
        var jd = SankrantiCalculator.FindSankranti(sign, 2082);
        double actual = SankrantiCalculator.SiderealLongitude(jd);
        AssertNear(expectedSidereal, actual, 1e-5, $"sign {sign}");
    }

    // ─────────────────────────────────────────────────────────────
    //  Sankrantis within a BS year are strictly ordered and ~1 month apart
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Sankrantis_BS2082_MonotonicAndSpacedOneMonth()
    {
        var jds = new double[12];
        for (int s = 0; s < 12; s++) jds[s] = SankrantiCalculator.FindSankranti(s, 2082).Value;

        for (int i = 1; i < 12; i++)
        {
            double gap = jds[i] - jds[i - 1];
            Assert.InRange(gap, 28.0, 32.0);   // sidereal months are 29.4–29.8d, ± seasonal variation
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  Public API validation
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(-1)]
    [InlineData(12)]
    [InlineData(100)]
    public void FindSankranti_InvalidSign_Throws(int signIndex)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SankrantiCalculator.FindSankranti(signIndex, 2082));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void FindMonthStartSankranti_InvalidMonth_Throws(int month)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SankrantiCalculator.FindMonthStartSankranti(2082, month));
    }

    [Fact]
    public void FindMonthStartSankranti_MatchesFindSankranti()
    {
        for (int m = 1; m <= 12; m++)
        {
            var byMonth = SankrantiCalculator.FindMonthStartSankranti(2082, m);
            var bySign = SankrantiCalculator.FindSankranti(m - 1, 2082);
            Assert.Equal(bySign.Value, byMonth.Value);
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  Sign names
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void SignNames_Have12Entries()
    {
        Assert.Equal(12, SankrantiCalculator.VedicsignNames.Length);
        Assert.Equal(12, SankrantiCalculator.WesternSignNames.Length);
        Assert.Equal("Mesha", SankrantiCalculator.VedicsignNames[0]);
        Assert.Equal("Meena", SankrantiCalculator.VedicsignNames[11]);
        Assert.Equal("Aries", SankrantiCalculator.WesternSignNames[0]);
        Assert.Equal("Pisces", SankrantiCalculator.WesternSignNames[11]);
    }
}
