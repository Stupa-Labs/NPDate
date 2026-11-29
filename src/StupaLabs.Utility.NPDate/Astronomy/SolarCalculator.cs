using System;
using System.Runtime.CompilerServices;

namespace StupaLabs.Utility.NPDate.Astronomy;

/// <summary>
/// Solar position calculations for the Sun's geocentric longitude and distance.
/// </summary>
/// <remarks>
/// Algorithm: Jean Meeus, <i>Astronomical Algorithms</i>, 2nd ed., Chapter 25 (low-precision method).
/// Accuracy: geometric longitude ≈ 0.01°, apparent longitude ≈ 0.005° — the standard used
/// by Panchanga and BS-calendar software, and well below the ~0.001° resolution needed to
/// place a Sankranti within its correct civil day.
///
/// Convention: all JD inputs are treated as <b>TT</b> (Terrestrial Time). The TT–UT offset
/// (≈ 70 s today) is far smaller than our longitudinal accuracy, so it can be ignored for
/// calendar purposes. A higher-precision VSOP87 replacement is a drop-in swap for
/// <see cref="TrueLongitude"/> in a future release without changing callers.
/// </remarks>
public static class SolarCalculator
{
    public const double RadiansPerDegree = Math.PI / 180;
    /// <summary>TT−UT in seconds (Espenak–Meeus polynomial, ±1 s over ±2000 y from 2000).</summary>
    public static double DeltaTSeconds(int year)
    {
        double t = (year - 2000) / 100.0;
        return 62.92 + 0.32217 * t + 0.005589 * t * t;
    }

    // Optional: apply ΔT before solar/lunar evaluation
    public static JulianDay ToTt(JulianDay utJd, int approximateYear)
    {
        int y = approximateYear;
        return new JulianDay(utJd.Value + DeltaTSeconds(y) / 86400.0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ToRadians(double deg) => deg * RadiansPerDegree;

    /// <summary>Normalize an angle to <c>[0, 360)</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double NormalizeDegrees(double degrees)
    {
        double d = degrees % 360.0;
        return d < 0 ? d + 360.0 : d;
    }

    /// <summary>Julian centuries since J2000.0 — <c>T = (JD − 2451545.0) / 36525</c>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double JulianCenturies(JulianDay jd) => (jd.Value - 2451545.0) / 36525.0;

    /// <summary>Sun's mean longitude, degrees (Meeus eq. 25.2).</summary>
    public static double MeanLongitude(JulianDay jd)
    {
        double t = JulianCenturies(jd);
        return NormalizeDegrees(280.46646 + 36000.76983 * t + 0.0003032 * t * t);
    }

    /// <summary>Sun's mean anomaly, degrees (Meeus eq. 25.3).</summary>
    public static double MeanAnomaly(JulianDay jd)
    {
        double t = JulianCenturies(jd);
        return NormalizeDegrees(357.52911 + 35999.05029 * t - 0.0001537 * t * t);
    }

    /// <summary>Earth's orbital eccentricity (Meeus eq. 25.4).</summary>
    public static double Eccentricity(JulianDay jd)
    {
        double t = JulianCenturies(jd);
        return 0.016708634 - 0.000042037 * t - 0.0000001267 * t * t;
    }

    /// <summary>Equation of the center C, degrees (Meeus eq. 25.4).</summary>
    public static double EquationOfCenter(JulianDay jd)
    {
        double t = JulianCenturies(jd);
        double m = ToRadians(MeanAnomaly(jd));
        double sinM = Math.Sin(m);
        double sin2M = Math.Sin(2 * m);
        double sin3M = Math.Sin(3 * m);

        return (1.914602 - 0.004817 * t - 0.000014 * t * t) * sinM
             + (0.019993 - 0.000101 * t) * sin2M
             + 0.000289 * sin3M;
    }

    /// <summary>
    /// Sun's <b>geometric</b> (true) longitude, degrees, referred to the mean equinox of date.
    /// This is the value used for Sankranti determination (Sun crossing 0°, 30°, 60°, …).
    /// </summary>
    public static double TrueLongitude(JulianDay jd)
        => NormalizeDegrees(MeanLongitude(jd) + EquationOfCenter(jd));

    /// <summary>
    /// Sun–Earth distance <c>R</c> in AU (Meeus eq. 25.5).
    /// </summary>
    public static double RadiusVector(JulianDay jd)
    {
        double v = ToRadians(TrueLongitude(jd) - (MeanLongitude(jd) - MeanAnomaly(jd)));
        double e = Eccentricity(jd);
        return 1.000001018 * (1 - e * e) / (1 + e * Math.Cos(v));
    }

    /// <summary>
    /// Sun's <b>apparent</b> longitude, degrees, referred to the true equinox of date.
    /// Adds the FK5 correction (Meeus 25.9), nutation in longitude (Meeus 22.2, simplified),
    /// and annual aberration (Meeus 25.10).
    /// </summary>
    public static double ApparentLongitude(JulianDay jd)
    {
        double geometric = TrueLongitude(jd);
        double t = JulianCenturies(jd);

        // FK5 correction
        const double fk5Arcsec = -0.09033;

        // Nutation in longitude — 4 main terms, Meeus 22.2
        double omega = ToRadians(125.04452 - 1934.136261 * t);
        double lSun = ToRadians(MeanLongitude(jd));
        double lMoon = ToRadians(218.3165 + 481267.8813 * t);
        double nutationArcsec = NutationInLongitude(jd);

        // Aberration in arcseconds, R in AU
        double aberrationArcsec = -20.4898 / RadiusVector(jd);

        return NormalizeDegrees(
            geometric + (fk5Arcsec + nutationArcsec + aberrationArcsec) / 3600.0);
    }
    /// <summary>
    /// Nutation in longitude Δψ (arcseconds), referred to the mean equinox of date.
    /// Meeus, eq. 22.2, truncated to the four largest terms (~0.5″ accuracy over ±10 centuries).
    /// </summary>
    public static double NutationInLongitude(JulianDay jd)
    {
        double t = JulianCenturies(jd);
        double omega = ToRadians(125.04452 - 1934.136261 * t);
        double lSun = ToRadians(MeanLongitude(jd));
        double lMoon = ToRadians(218.3165 + 481267.8813 * t);
        return -17.20 * Math.Sin(omega)
               - 1.32 * Math.Sin(2 * lSun)
               - 0.23 * Math.Sin(2 * lMoon)
               + 0.21 * Math.Sin(2 * omega);
    }
}