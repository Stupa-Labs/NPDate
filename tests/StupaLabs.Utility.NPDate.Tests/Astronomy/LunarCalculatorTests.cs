using StupaLabs.Utility.NPDate.Astronomy;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Astronomy;

[Trait("Category", "Astronomy")]
public class LunarCalculatorTests
{
    // Meeus Example 47.a — 1992 April 12.0 TD → JD = 2448724.5
    private static readonly JulianDay ExampleJd = new(2448724.5);

    private static void AssertNear(double expected, double actual, double tol, string? label = null)
        => Assert.True(Math.Abs(expected - actual) <= tol,
            $"{label ?? "Value"} off: expected {expected:R}, actual {actual:R}, diff {Math.Abs(expected - actual):E3}");

    // ─────────────────────────────────────────────────────────────
    //  Mean arguments — Meeus 47.a
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void ReferenceDate_JdIsCorrect()
        => Assert.Equal(2448724.5, JulianDay.FromDateOnly(new DateOnly(1992, 4, 12)).Value, 9);

    [Theory]
    [InlineData("Lp", 134.290182)]
    [InlineData("D", 113.842304)]
    [InlineData("M", 97.643514)]
    [InlineData("Mp", 5.150833)]
    [InlineData("F", 219.889721)]
    public void MeanArgument_MatchesMeeus(string name, double expected)
    {
        double actual = name switch
        {
            "Lp" => LunarCalculator.MeanLongitude(ExampleJd),
            "D" => LunarCalculator.MeanElongation(ExampleJd),
            "M" => LunarCalculator.MeanSolarAnomaly(ExampleJd),
            "Mp" => LunarCalculator.MeanLunarAnomaly(ExampleJd),
            "F" => LunarCalculator.MeanArgumentOfLatitude(ExampleJd),
            _ => throw new ArgumentException(nameof(name))
        };
        AssertNear(expected, actual, 1e-5, name);
    }

    [Fact]
    public void EccentricityCorrection_MatchesMeeus()
        => AssertNear(1.000194, LunarCalculator.EccentricityCorrection(ExampleJd), 1e-6, "E");

    // ─────────────────────────────────────────────────────────────
    //  Longitude — Meeus 47.a  (λ = 133.162655°)
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void TrueLongitude_MatchesMeeus()
        => AssertNear(133.162655, LunarCalculator.TrueLongitude(ExampleJd), 1e-3, "λ geometric");

    [Fact]
    public void ApparentLongitude_CloseToGeometric()
    {
        // Nutation at this epoch ≈ −0.0013° — apparent differs from geometric by < 0.01°
        double diff = LunarCalculator.ApparentLongitude(ExampleJd) - LunarCalculator.TrueLongitude(ExampleJd);
        Assert.InRange(diff, -0.01, 0.01);
    }

    // ─────────────────────────────────────────────────────────────
    //  Motion & cycle sanity
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Longitude_MonotonicAcrossOneMonth()
    {
        var start = JulianDay.FromDateOnly(new DateOnly(2026, 1, 1));
        double prev = LunarCalculator.TrueLongitude(start);
        double totalMotion = 0.0;

        for (int d = 1; d < 28; d++)
        {
            double raw = LunarCalculator.TrueLongitude(start + d);
            double step = raw - prev;
            if (step < -180) step += 360;  // unwrap
            Assert.InRange(step, 10.0, 16.0);  // Moon moves 11.8–15.4°/day
            totalMotion += step;
            prev = raw;
        }

        // 28 days ≈ full lunar revolution + a bit (≈ 360° + 28×~1°/day of sun motion)
        Assert.InRange(totalMotion, 340.0, 400.0);
    }

    [Fact]
    public void MoonSunElongation_CoversFullCircleIn30Days()
    {
        var start = JulianDay.FromDateOnly(new DateOnly(2024, 1, 1));
        double prev = LunarCalculator.MoonSunElongation(start);
        double accum = 0.0;

        for (int d = 1; d <= 30; d++)
        {
            double raw = LunarCalculator.MoonSunElongation(start + d);
            double step = raw - prev;
            if (step < -180) step += 360;
            Assert.InRange(step, 10.0, 15.0);  // net 12.19°/day
            accum += step;
            prev = raw;
        }

        Assert.InRange(accum, 340.0, 400.0);  // ~1 synodic month coverage
    }

    // ─────────────────────────────────────────────────────────────
    //  Eclipse anchors — the strongest real-world validation
    // ─────────────────────────────────────────────────────────────

    // Total solar eclipse — 2024-04-08 18:17 UTC → new moon
    // At 2024-04-08 12:00 UTC we are ~6 h before alignment → elongation ≈ 357°–3°
    [Fact]
    public void TotalSolarEclipseAnchor_IsNearNewMoon()
    {
        double elong = LunarCalculator.MoonSunElongation(
            JulianDay.FromDateTime(new DateTime(2024, 4, 8, 12, 0, 0, DateTimeKind.Utc)));

        double distFromZero = Math.Min(elong, 360 - elong);
        Assert.InRange(distFromZero, 0.0, 5.0);
    }

    // Total lunar eclipse — 2024-03-25 07:12 UTC → full moon
    // At 2024-03-25 12:00 UTC we are ~5 h after alignment → elongation ≈ 183°
    [Fact]
    public void TotalLunarEclipseAnchor_IsNearFullMoon()
    {
        double elong = LunarCalculator.MoonSunElongation(
            JulianDay.FromDateTime(new DateTime(2024, 3, 25, 12, 0, 0, DateTimeKind.Utc)));

        double distFrom180 = Math.Abs(elong - 180);
        Assert.InRange(distFrom180, 0.0, 5.0);
    }

    // ─────────────────────────────────────────────────────────────
    //  Range: elongation is always in [0, 360)
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Elongation_AlwaysInNormalizedRange()
    {
        var start = JulianDay.FromDateOnly(new DateOnly(2020, 1, 1));
        for (int d = 0; d < 365 * 5; d += 7)
        {
            double e = LunarCalculator.MoonSunElongation(start + d);
            Assert.InRange(e, 0.0, 360.0);
            Assert.True(e < 360.0, $"elongation must be < 360, got {e:R}");
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  J2000 anchor
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void J2000_MeanLongitude_MatchesMeeus()
        => AssertNear(218.3164477, LunarCalculator.MeanLongitude(JulianDay.J2000), 1e-6);
}
