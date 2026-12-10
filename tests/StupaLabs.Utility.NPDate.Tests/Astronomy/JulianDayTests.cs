using StupaLabs.Utility.NPDate.Astronomy;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Astronomy;

[Trait("Category", "Astronomy")]
public class JulianDayTests
{
    private const double Tol = 1e-6;

    private static void AssertNear(double expected, double actual, double tol = Tol)
        => Assert.True(Math.Abs(expected - actual) < tol,
            $"Expected {expected:R}, actual {actual:R}, diff {Math.Abs(expected - actual):E3}");

    // ─────────────────────────────────────────────────────────────
    //  Meeus Table 7.a — Gregorian → JD
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2000, 1, 1.5, 2451545.0)]
    [InlineData(1999, 1, 1.0, 2451179.5)]
    [InlineData(1987, 1, 27.0, 2446822.5)]
    [InlineData(1987, 6, 19.5, 2446966.0)]
    [InlineData(1988, 1, 27.0, 2447187.5)]
    [InlineData(1988, 6, 19.5, 2447332.0)]
    [InlineData(1900, 1, 1.0, 2415020.5)]
    [InlineData(1600, 1, 1.0, 2305447.5)]
    [InlineData(1600, 12, 31.0, 2305812.5)]
    [InlineData(1957, 10, 4.81, 2436116.31)]
    public void GregorianToJd_MatchesMeeus(int y, int m, double d, double expectedJd)
    {
        double jd = JulianDay.FromGregorianToJd(y, m, d);
        AssertNear(expectedJd, jd);
    }

    // ─────────────────────────────────────────────────────────────
    //  Meeus Table 7.a — Julian → JD (historical dates)
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(837, 4, 10.3, 2026871.8)]
    [InlineData(-123, 12, 31.0, 1676496.5)]
    [InlineData(-122, 1, 1.0, 1676497.5)]
    [InlineData(-1000, 7, 12.5, 1356001.0)]
    [InlineData(-1000, 2, 29.0, 1355866.5)]
    [InlineData(-1001, 8, 17.9, 1355671.4)]
    [InlineData(-4712, 1, 1.5, 0.0)]
    public void JulianToJd_MatchesMeeus(int y, int m, double d, double expectedJd)
    {
        double jd = JulianDay.FromJulianToJd(y, m, d);
        AssertNear(expectedJd, jd);
    }

    // ─────────────────────────────────────────────────────────────
    //  JD → calendar  (round-trip)
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2451545.0, 2000, 1, 1.5, true)]
    [InlineData(2436116.31, 1957, 10, 4.81, true)]
    [InlineData(2305447.5, 1600, 1, 1.0, true)]
    [InlineData(2026871.8, 837, 4, 10.3, false)]   // Julian calendar
    [InlineData(1676496.5, -123, 12, 31.0, false)]
    [InlineData(1356001.0, -1000, 7, 12.5, false)]
    [InlineData(0.0, -4712, 1, 1.5, false)]
    public void JdToCalendar_MatchesMeeus(double jd, int ey, int em, double ed, bool expectGregorian)
    {
        new JulianDay(jd).ToCalendar(out int y, out int m, out double d, out bool isG);

        Assert.Equal(ey, y);
        Assert.Equal(em, m);
        AssertNear(ed, d);
        Assert.Equal(expectGregorian, isG);
    }

    // ─────────────────────────────────────────────────────────────
    //  Round-trip: date → JD → date
    // ─────────────────────────────────────────────────────────────
    [Theory]
    [InlineData(2000, 1, 1)]
    [InlineData(1943, 4, 14)]    // BS 2000-01-01 (the BS epoch — used in Step 6)
    [InlineData(1582, 10, 15)]    // first Gregorian day
    [InlineData(1900, 1, 1)]
    [InlineData(2026, 11, 17)]
    public void RoundTrip_GregorianDateOnly(int y, int m, int d)
    {
        var input = new DateOnly(y, m, d);
        var jd = JulianDay.FromDateOnly(input);
        var back = jd.ToDateOnly();
        Assert.Equal(input, back);
    }

    [Fact]
    public void DateOnly_MinValue_RoundTrips()
    {
        var input = DateOnly.MinValue;
        Assert.Equal(input, JulianDay.FromDateOnly(input).ToDateOnly());
    }

    [Fact]
    public void DateOnly_MaxValue_RoundTrips()
    {
        var input = DateOnly.MaxValue;
        Assert.Equal(input, JulianDay.FromDateOnly(input).ToDateOnly());
    }

    // ─────────────────────────────────────────────────────────────
    //  DateTime precision (to the second)
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void RoundTrip_DateTime_ToSecond()
    {
        var input = new DateTime(2026, 11, 17, 14, 35, 42, DateTimeKind.Unspecified);
        var jd = JulianDay.FromDateTime(input);
        var back = jd.ToDateTime();
        Assert.Equal(input, back);
    }

    // ─────────────────────────────────────────────────────────────
    //  Arithmetic
    // ─────────────────────────────────────────────────────────────
    [Fact]
    public void AddingOneDay_AdvancesDateByOne()
    {
        var jd = JulianDay.FromDateOnly(new DateOnly(2026, 11, 17));
        var next = (jd + 1.0).ToDateOnly();
        Assert.Equal(new DateOnly(2026, 11, 18), next);
    }

    [Fact]
    public void DifferenceOfTwoJds_EqualsDaysBetween()
    {
        var a = JulianDay.FromDateOnly(new DateOnly(2026, 11, 17));
        var b = JulianDay.FromDateOnly(new DateOnly(2026, 12, 17));
        Assert.Equal(30.0, b - a, tolerance: 1e-9);
    }

    [Theory]
    [InlineData(1, 1, 1)]   // DateOnly.MinValue
    [InlineData(100, 12, 31)]
    [InlineData(500, 2, 28)]
    [InlineData(1500, 6, 15)]
    [InlineData(1582, 10, 14)]   // last day before Gregorian reform (treated as proleptic Gregorian by .NET)
    public void RoundTrip_ProlepticGregorian_BeforeReform(int y, int m, int d)
    {
        var input = new DateOnly(y, m, d);
        Assert.Equal(input, JulianDay.FromDateOnly(input).ToDateOnly());
    }

    [Fact]
    public void RoundTrip_DateTime_BeforeReform()
    {
        var input = new DateTime(1500, 6, 15, 9, 12, 30, DateTimeKind.Unspecified);
        Assert.Equal(input, JulianDay.FromDateTime(input).ToDateTime());
    }

    [Fact]
    public void ToDateTime_MidnightBoundary_DoesNotThrow()
    {
        var random = new Random(7319);
        for (int i = 0; i < 100; i++)
        {
            var date = new DateOnly(random.Next(2, 9998), random.Next(1, 13), 1).AddDays(random.Next(0, 27));
            double midnight = JulianDay.FromDateOnly(date).Value;
            _ = new JulianDay(midnight - 1e-6).ToDateTime();
            _ = new JulianDay(midnight).ToDateTime();
            _ = new JulianDay(midnight + 1e-6).ToDateTime();
        }
    }
}
