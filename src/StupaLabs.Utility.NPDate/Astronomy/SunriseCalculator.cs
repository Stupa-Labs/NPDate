using System;

namespace StupaLabs.Utility.NPDate.Astronomy;

/// <summary>
/// Approximate sunrise / sunset times for a given observer location.
/// </summary>
/// <remarks>
/// Algorithm: Jean Meeus, <i>Astronomical Algorithms</i>, 2nd ed., Chapter 15
/// (simplified). Accuracy ≈ 1–2 minutes, which is ample for festival-day
/// determination and panchanga work. Not used by the month-length builder
/// (see <see cref="Calendar.BsMonthBuilder"/> for why), but exposed for
/// future panchanga and ritual-timing features.
/// </remarks>
public static class SunriseCalculator
{
    /// <summary>Kathmandu — the reference location for the Nepal almanac.</summary>
    public const double KathmanduLatitude = 27.7172;
    public const double KathmanduLongitude = 85.3240;   // east positive

    /// <summary>Standard altitude of the Sun's centre at rising/setting: −0.8333°.</summary>
    private const double StandardAltitudeDeg = -0.8333;

    /// <summary>
    /// Sunrise time (as a Julian Day) for the civil day containing <paramref name="jd"/>.
    /// </summary>
    /// <param name="jd">Any JD on the target civil day (used only to pick the date).</param>
    /// <param name="latitude">Observer latitude in degrees (north positive).</param>
    /// <param name="longitude">Observer longitude in degrees (east positive).</param>
    public static JulianDay Sunrise(
        JulianDay jd,
        double latitude = KathmanduLatitude,
        double longitude = KathmanduLongitude)
    {
        double jdMidnightUt = Math.Floor(jd.Value - 0.5) + 0.5;

        // Iterate twice for accuracy: first estimate at midnight, then at the estimated sunrise.
        double sunriseUtHours = EstimateSunriseUtHours(jdMidnightUt, latitude, longitude);
        sunriseUtHours = EstimateSunriseUtHours(jdMidnightUt + sunriseUtHours / 24.0,
                                                latitude, longitude);

        return new JulianDay(jdMidnightUt + sunriseUtHours / 24.0);
    }

    /// <summary>Sunset time (as a Julian Day) for the civil day containing <paramref name="jd"/>.</summary>
    public static JulianDay Sunset(
        JulianDay jd,
        double latitude = KathmanduLatitude,
        double longitude = KathmanduLongitude)
    {
        double jdMidnightUt = Math.Floor(jd.Value - 0.5) + 0.5;
        double sunsetUtHours = EstimateSunsetUtHours(jdMidnightUt, latitude, longitude);
        sunsetUtHours = EstimateSunsetUtHours(jdMidnightUt + sunsetUtHours / 24.0,
                                              latitude, longitude);
        return new JulianDay(jdMidnightUt + sunsetUtHours / 24.0);
    }

    // ─────────────────────────────────────────────────────────────
    //  Core helpers
    // ─────────────────────────────────────────────────────────────

    private static double EstimateSunriseUtHours(double jd, double latDeg, double lonDeg)
        => ComputeEventUtHours(jd, latDeg, lonDeg, rising: true);

    private static double EstimateSunsetUtHours(double jd, double latDeg, double lonDeg)
        => ComputeEventUtHours(jd, latDeg, lonDeg, rising: false);

    private static double ComputeEventUtHours(double jd, double latDeg, double lonDeg, bool rising)
    {
        double lambda = SolarCalculator.ApparentLongitude(new JulianDay(jd)) * Math.PI / 180.0;
        double t = SolarCalculator.JulianCenturies(new JulianDay(jd));
        double epsilon = (23.4392911 - 0.0130042 * t) * Math.PI / 180.0;

        double sinLambda = Math.Sin(lambda);
        double declination = Math.Asin(Math.Sin(epsilon) * sinLambda);

        double latRad = latDeg * Math.PI / 180.0;
        double h0Rad = StandardAltitudeDeg * Math.PI / 180.0;

        double cosH = (Math.Sin(h0Rad) - Math.Sin(latRad) * Math.Sin(declination))
                    / (Math.Cos(latRad) * Math.Cos(declination));

        if (cosH < -1.0 || cosH > 1.0)
            throw new InvalidOperationException(
                "Sun does not rise or set on this date at the given latitude (polar day/night).");

        double Hdeg = Math.Acos(cosH) * 180.0 / Math.PI;

        // Solar transit (local apparent noon) in UT hours
        double transitUt = 12.0 - lonDeg / 15.0;

        return rising
            ? transitUt - Hdeg / 15.0
            : transitUt + Hdeg / 15.0;
    }
}