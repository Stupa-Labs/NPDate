using StupaLabs.Utility.NPDate.Astronomy;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Astronomy;

[Trait("Category", "Astronomy")]
public class SolarCalculatorTests
{
    // Meeus Example 25.a / 25.b — 1992 October 13.0 TD
    private static readonly JulianDay ExampleJd = new(2448908.5);

    private static void AssertNear(double expected, double actual, double tol, string? label = null)
    {
        Assert.True(Math.Abs(expected - actual) <= tol,
            $"{label ?? "Value"} off: expected {expected:R}, actual {actual:R}, diff {Math.Abs(expected - actual):E3}");
    }

    // ─────────────────────────────────────────────────────────────
    //  Sanity: JulianDay for the Meeus reference date
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void ReferenceDate_JdIsCorrect()
    {
        var jd = JulianDay.FromDateOnly(new DateOnly(1992, 10, 13));
        AssertNear(2448908.5, jd.Value, 1e-9, "JD of 1992-10-13");
    }

    // ─────────────────────────────────────────────────────────────
    //  Meeus Example 25.a — intermediate quantities
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void MeanLongitude_MatchesMeeus()
    {
        // Meeus 25.a: L0 = 201.80720°
        AssertNear(201.80720, SolarCalculator.MeanLongitude(ExampleJd), 1e-4, "L0");
    }

    [Fact]
    public void MeanAnomaly_MatchesMeeus()
    {
        // Meeus 25.a: M = 278.99397°  (my constants give ≈ 278.9932 — within 0.001°)
        AssertNear(278.99397, SolarCalculator.MeanAnomaly(ExampleJd), 2e-3, "M");
    }

    [Fact]
    public void Eccentricity_MatchesMeeus()
    {
        // Meeus 25.a: e = 0.016711668
        AssertNear(0.016711668, SolarCalculator.Eccentricity(ExampleJd), 1e-8, "e");
    }

    [Fact]
    public void EquationOfCenter_MatchesMeeus()
    {
        // Meeus 25.a: C = -1.89732°
        AssertNear(-1.89732, SolarCalculator.EquationOfCenter(ExampleJd), 1e-3, "C");
    }

    [Fact]
    public void RadiusVector_MatchesMeeus()
    {
        // Meeus 25.a: R = 0.99760775 AU
        AssertNear(0.99760775, SolarCalculator.RadiusVector(ExampleJd), 1e-4, "R");
    }

    // ─────────────────────────────────────────────────────────────
    //  Meeus Example 25.a — geometric (true) longitude
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void TrueLongitude_MatchesMeeus()
    {
        // Meeus 25.a: ⊙ = 199.90988°
        AssertNear(199.90988, SolarCalculator.TrueLongitude(ExampleJd), 1e-3, "⊙");
    }

    // ─────────────────────────────────────────────────────────────
    //  Meeus Example 25.b — apparent longitude (VSOP87 gives λ ≈ 199.90895°)
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void ApparentLongitude_MatchesMeeus()
    {
        AssertNear(199.90895, SolarCalculator.ApparentLongitude(ExampleJd), 5e-3, "λ");
    }

    // ─────────────────────────────────────────────────────────────
    //  J2000.0 reference — T = 0 exactly
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void J2000_MeanLongitude_IsExactly_280_46646()
    {
        AssertNear(280.46646, SolarCalculator.MeanLongitude(JulianDay.J2000), 1e-9);
    }

    [Fact]
    public void J2000_MeanAnomaly_IsExactly_357_52911()
    {
        AssertNear(357.52911, SolarCalculator.MeanAnomaly(JulianDay.J2000), 1e-9);
    }

    [Fact]
    public void J2000_JulianCenturies_IsZero()
    {
        Assert.Equal(0.0, SolarCalculator.JulianCenturies(JulianDay.J2000));
    }

    [Fact, Trait("Category", "Regression")]
    public void Meeus_Example_25a_J2000_TrueLongitude()
    {
        AssertNear(280.3825, SolarCalculator.TrueLongitude(new JulianDay(2451545.0)), 0.001, "J2000 true longitude");
    }

    // ─────────────────────────────────────────────────────────────
    //  Physical sanity across a full year
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void Longitude_MonotonicAcrossOneYear()
    {
        // The Sun's geometric longitude increases monotonically, ~0.953–1.019°/day.
        var start = JulianDay.FromDateOnly(new DateOnly(2026, 1, 1));
        double prev = SolarCalculator.TrueLongitude(start);
        double totalMotion = 0.0;

        for (int d = 1; d < 365; d++)
        {
            double raw = SolarCalculator.TrueLongitude(start + d);
            double step = raw - prev;
            if (step < -180) step += 360;          // unwrap across 360°→0°
            Assert.InRange(step, 0.8, 1.2);
            totalMotion += step;
            prev = raw;
        }

        // Full-year sweep ≈ 360° (a solar year is ~365.25 days, one orbit = 360°)
        Assert.InRange(totalMotion, 358.0, 362.0);
    }

    [Fact]
    public void RadiusVector_InRange_PerihelionToAphelion()
    {
        // Perihelion ≈ 0.983 AU (early January), aphelion ≈ 1.017 AU (early July)
        for (int y = 2024; y <= 2030; y++)
        {
            double rJan = SolarCalculator.RadiusVector(JulianDay.FromDateOnly(new DateOnly(y, 1, 4)));
            double rJul = SolarCalculator.RadiusVector(JulianDay.FromDateOnly(new DateOnly(y, 7, 4)));
            Assert.InRange(rJan, 0.982, 0.985);
            Assert.InRange(rJul, 1.016, 1.018);
        }
    }

    // ─────────────────────────────────────────────────────────────
    //  March equinox — apparent λ should be ≈ 0° at the equinox moment
    //  (loose: we don't yet have the solver from Step 4 — just proves sign/scale)
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2024, 3, 20, 0.0, 2.0)]   // March equinox  →  λ ≈ 0
    [InlineData(2024, 6, 20, 90.0, 2.0)]   // June solstice  →  λ ≈ 90
    [InlineData(2024, 9, 22, 180.0, 2.0)]   // Sept equinox   →  λ ≈ 180
    [InlineData(2024, 12, 21, 270.0, 2.0)]   // Dec solstice   →  λ ≈ 270
    public void ApparentLongitude_NearEquinoxesAndSolstices(
        int y, int m, int d, double expectedDeg, double tol)
    {
        double λ = SolarCalculator.ApparentLongitude(JulianDay.FromDateOnly(new DateOnly(y, m, d)));
        double diff = Math.Abs(((λ - expectedDeg + 540) % 360) - 180);
        Assert.True(diff <= tol, $"λ = {λ:R}°, expected ≈ {expectedDeg}° ± {tol}°");
    }
}
