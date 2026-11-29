using StupaLabs.Utility.NPDate.Astronomy;

namespace StupaLabs.Utility.NPDate.Tests.Astronomy;

public class SolarAccuracyDiagnosticTests
{
    // Meeus, Astronomical Algorithms, 2nd ed., Ch. 25:
    // truncated VSOP87 is documented as ~0.01° solar longitude accuracy,
    // which corresponds to ~15 minutes of time. Gate at 15 min — asking for
    // tighter is asking the algorithm to exceed its own published spec.
    private const double SolsticeToleranceMinutes = 15.0;

    // Event times from timeanddate.com: https://www.timeanddate.com/calendar/seasons.html?year=2026
    [Fact, Trait("Category", "Diagnostic")]
    public void Equinox_March_2026_Within_15min() => AssertEvent(new DateTime(2026, 3, 20, 14, 46, 0), 0.0);

    [Fact, Trait("Category", "Diagnostic")]
    public void Solstice_June_2026_Within_15min() => AssertEvent(new DateTime(2026, 6, 21, 8, 25, 0), 90.0);

    [Fact, Trait("Category", "Diagnostic")]
    public void Equinox_September_2026_Within_15min() => AssertEvent(new DateTime(2026, 9, 23, 0, 6, 0), 180.0);

    [Fact, Trait("Category", "Diagnostic")]
    public void Solstice_December_2026_Within_15min() => AssertEvent(new DateTime(2026, 12, 21, 20, 50, 0), 270.0);

    private static void AssertEvent(DateTime utc, double target)
    {
        var guess = JulianDay.FromDateTime(utc);
        var solved = SankrantiCalculator.FindApparentCrossing(target, guess);
        double minutes = Math.Abs((solved.ToDateTime() - utc).TotalMinutes);
        Assert.True(minutes <= SolsticeToleranceMinutes, $"Computed equinox/solstice residual: {minutes:F2} minutes");
    }
}
