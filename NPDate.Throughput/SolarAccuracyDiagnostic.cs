using StupaLabs.Utility.NPDate.Astronomy;

public static class SolarAccuracyDiagnostic
{
    /// <summary>Prints solved UTC times and residuals at the 2026 equinoxes and solstices.</summary>
    public static void CheckSolarAccuracy()
    {
        Check(new DateTime(2026, 3, 20, 14, 46, 0, DateTimeKind.Unspecified), 0.0, "March equinox");
        Check(new DateTime(2026, 6, 21, 8, 25, 0, DateTimeKind.Unspecified), 90.0, "June solstice");
        Check(new DateTime(2026, 9, 23, 0, 6, 0, DateTimeKind.Unspecified), 180.0, "September equinox");
        Check(new DateTime(2026, 12, 21, 20, 50, 0, DateTimeKind.Unspecified), 270.0, "December solstice");

        var publishedJd = new JulianDay(2461361.320139);
        double referenceMomentJd = JulianDay.FromGregorianToJd(2026, 11, 16.0 + (19 + 41 / 60.0) / 24.0);
        Console.WriteLine($"Brischik 2083 fixture JD {publishedJd.Value:F6} converts to {publishedJd.ToDateTime():yyyy-MM-dd HH:mm:ss} UTC; Lahiri {SankrantiCalculator.LahiriAyanamsa(publishedJd):F6}°");
        Console.WriteLine($"2026-11-16 19:41 UTC is JD {referenceMomentJd:F6}; Lahiri {SankrantiCalculator.LahiriAyanamsa(new JulianDay(referenceMomentJd)):F6}°");
    }

    private static void Check(DateTime utc, double target, string label)
    {
        var guess = JulianDay.FromDateTime(utc);
        var tropical = SankrantiCalculator.FindTropicalCrossing(target, guess).ToDateTime();
        var apparent = SankrantiCalculator.FindApparentCrossing(target, guess).ToDateTime();
        double siderealTarget = SolarCalculator.NormalizeDegrees(target - SankrantiCalculator.LahiriAyanamsa(guess));
        var sidereal = SankrantiCalculator.FindSiderealCrossing(siderealTarget, guess).ToDateTime();
        Console.WriteLine($"{label}: expected {utc:yyyy-MM-dd HH:mm} UTC; tropical {tropical:HH:mm:ss} ({(tropical - utc).TotalMinutes:+0.00;-0.00;0.00} min); apparent {apparent:HH:mm:ss} ({(apparent - utc).TotalMinutes:+0.00;-0.00;0.00} min); sidereal {sidereal:HH:mm:ss} ({(sidereal - utc).TotalMinutes:+0.00;-0.00;0.00} min)");
    }
}
