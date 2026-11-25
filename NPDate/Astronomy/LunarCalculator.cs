using System;
using System.Runtime.CompilerServices;

namespace StupaLabs.Utility.NPDate.Astronomy;

/// <summary>
/// Lunar position calculations for the Moon's geocentric longitude.
/// </summary>
/// <remarks>
/// Algorithm: Jean Meeus, <i>Astronomical Algorithms</i>, 2nd ed., Chapter 47
/// (ELP-2000/82 truncated to 60 periodic terms). Accuracy: longitude ≈ 0.01°,
/// adequate for Tithi, Panchanga, and BS-calendar purposes. A full 395-term
/// ELP-2000/82 implementation can drop in later without changing callers.
///
/// Convention: all JD inputs are Terrestrial Time (TT). TT–UT difference is
/// immaterial for calendar and Panchanga purposes; UT-based precision is
/// preserved automatically by <see cref="JulianDay"/>.
/// </remarks>
public static class LunarCalculator
{
    private const double RadiansPerDegree = Math.PI / 180.0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ToRadians(double d) => d * RadiansPerDegree;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double Normalize(double d) => SolarCalculator.NormalizeDegrees(d);

    // ─────────────────────────────────────────────────────────────
    //  Mean arguments — Meeus 47.1 … 47.5
    // ─────────────────────────────────────────────────────────────
    public static double MeanLongitude(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        double t2 = t * t, t3 = t2 * t, t4 = t3 * t;
        return Normalize(218.3164477 + 481267.88123421 * t
                         - 0.0015786 * t2 + t3 / 538841 - t4 / 65194000);
    }

    public static double MeanElongation(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        double t2 = t * t, t3 = t2 * t, t4 = t3 * t;
        return Normalize(297.8501921 + 445267.1114034 * t
                         - 0.0018819 * t2 + t3 / 545868 - t4 / 113065000);
    }

    public static double MeanSolarAnomaly(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        double t2 = t * t, t3 = t2 * t;
        return Normalize(357.5291092 + 35999.0502909 * t - 0.0001536 * t2 + t3 / 24490000);
    }

    public static double MeanLunarAnomaly(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        double t2 = t * t, t3 = t2 * t, t4 = t3 * t;
        return Normalize(134.9633964 + 477198.8675055 * t
                         + 0.0087414 * t2 + t3 / 69699 - t4 / 14712000);
    }

    public static double MeanArgumentOfLatitude(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        double t2 = t * t, t3 = t2 * t, t4 = t3 * t;
        return Normalize(93.2720950 + 483202.0175233 * t
                         - 0.0036539 * t2 - t3 / 3526000 + t4 / 863310000);
    }

    public static double A1(JulianDay jd)
        => Normalize(119.75 + 131.849 * SolarCalculator.JulianCenturies(jd));

    public static double A2(JulianDay jd)
        => Normalize(53.09 + 479264.290 * SolarCalculator.JulianCenturies(jd));

    public static double A3(JulianDay jd)
        => Normalize(313.45 + 481266.484 * SolarCalculator.JulianCenturies(jd));

    /// <summary>Correction factor E for terms involving the Sun's mean anomaly.</summary>
    public static double EccentricityCorrection(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        return 1 - 0.002516 * t - 0.0000074 * t * t;
    }

    // ─────────────────────────────────────────────────────────────
    //  Longitude — Meeus 47.A
    // ─────────────────────────────────────────────────────────────

    /// <summary>Moon's <b>geometric</b> longitude, degrees (Meeus 47.a gives 133.162655°).</summary>
    public static double TrueLongitude(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        double lp = MeanLongitude(jd);
        double d = MeanElongation(jd);
        double m = MeanSolarAnomaly(jd);
        double mp = MeanLunarAnomaly(jd);
        double f = MeanArgumentOfLatitude(jd);
        double e = EccentricityCorrection(jd);

        double dRad = ToRadians(d);
        double mRad = ToRadians(m);
        double mpRad = ToRadians(mp);
        double fRad = ToRadians(f);

        double sumL = 0.0;

        for (int i = 0; i < Terms.Length; i += 6)
        {
            int dC = Terms[i];
            int mC = Terms[i + 1];
            int mpC = Terms[i + 2];
            int fC = Terms[i + 3];
            int lC = Terms[i + 4];

            double arg = dC * dRad + mC * mRad + mpC * mpRad + fC * fRad;

            int absM = mC < 0 ? -mC : mC;
            double eFactor = absM switch { 0 => 1.0, 1 => e, 2 => e * e, _ => 1.0 };

            sumL += lC * eFactor * Math.Sin(arg);
        }

        // Additive corrections — Meeus p. 342
        sumL += 3958 * Math.Sin(ToRadians(A1(jd)));
        sumL += 1962 * Math.Sin(ToRadians(lp - f));
        sumL += 318 * Math.Sin(ToRadians(A2(jd)));

        return Normalize(lp + sumL / 1_000_000.0);
    }

    /// <summary>
    /// Moon's <b>apparent</b> longitude, degrees (geometric + nutation).
    /// Aberration is negligible for the Moon (~0.7″) and omitted.
    /// </summary>
    public static double ApparentLongitude(JulianDay jd)
        => Normalize(TrueLongitude(jd) + SolarCalculator.NutationInLongitude(jd) / 3600.0);

    // ─────────────────────────────────────────────────────────────
    //  Phase helpers — for Tithi (Step 5)
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Moon–Sun elongation in degrees, 0–360°.
    /// 0° = new moon, 90° = first quarter, 180° = full moon, 270° = last quarter.
    /// Tithi = floor(elongation / 12) + 1 (Step 5).
    /// </summary>
    public static double MoonSunElongation(JulianDay jd)
        => Normalize(TrueLongitude(jd) - SolarCalculator.TrueLongitude(jd));

    // ─────────────────────────────────────────────────────────────
    //  Meeus Table 47.A — 60 periodic terms
    //  Format: D, M, M', F, l-coefficient (1e-6°), r-coefficient (1e-3 km)
    // ─────────────────────────────────────────────────────────────
    private static readonly int[] Terms =
    {
    //   D   M  M'  F      l         r
         0,  0,  1,  0,  6288774, -20905355,
         2,  0, -1,  0,  1274027,  -3699111,
         2,  0,  0,  0,   658314,  -2955968,
         0,  0,  2,  0,   213618,   -569925,
         0,  1,  0,  0,  -185116,     48888,
         0,  0,  0,  2,  -114332,     -3149,
         2,  0, -2,  0,    58793,    246158,
         2, -1, -1,  0,    57066,   -152138,
         2,  0,  1,  0,    53322,   -170733,
         2, -1,  0,  0,    45758,   -204586,
         0,  1, -1,  0,   -40923,   -129620,
         1,  0,  0,  0,   -34720,    108743,
         0,  1,  1,  0,   -30383,    104755,
         2,  0,  0, -2,    15327,     10321,
         0,  0,  1,  2,   -12528,         0,
         0,  0,  1, -2,    10980,     79661,
         4,  0, -1,  0,    10675,    -34782,
         0,  0,  3,  0,    10034,    -23210,
         4,  0, -2,  0,     8548,    -21636,
         2,  1, -1,  0,    -7888,     24208,
         2,  1,  0,  0,    -6766,     30824,
         1,  0, -1,  0,    -5163,     -8379,
         1,  1,  0,  0,     4987,    -16675,
         2, -1,  1,  0,     4036,    -12831,
         2,  0,  2,  0,     3994,    -10445,
         4,  0,  0,  0,     3861,    -11650,
         2,  0, -3,  0,     3665,     14403,
         0,  1, -2,  0,    -2689,     -7003,
         2,  0, -1,  2,    -2602,         0,
         2, -1, -2,  0,     2390,     10056,
         1,  0,  1,  0,    -2348,      6322,
         2, -2,  0,  0,     2236,     -9884,
         0,  1,  2,  0,    -2120,      5751,
         0,  2,  0,  0,    -2069,         0,
         2, -2, -1,  0,     2048,     -4950,
         2,  0,  1, -2,    -1773,      4130,
         2,  0,  0,  2,    -1595,         0,
         4, -1, -1,  0,     1215,     -3958,
         0,  0,  2,  2,    -1110,         0,
         3,  0, -1,  0,     -892,      3258,
         2,  1,  1,  0,     -810,      2616,
         4, -1, -2,  0,      759,     -1897,
         0,  2, -1,  0,     -713,     -2117,
         2,  2, -1,  0,     -700,      2354,
         2,  1, -2,  0,      691,         0,
         2, -1,  0, -2,      596,         0,
         4,  0,  1,  0,      549,     -1423,
         0,  0,  4,  0,      537,     -1117,
         4, -1,  0,  0,      520,     -1571,
         1,  0, -2,  0,     -487,     -1739,
         2,  1,  0, -2,     -399,         0,
         0,  0,  2, -2,     -381,     -4421,
         1,  1,  1,  0,      351,         0,
         3,  0, -2,  0,     -340,         0,
         4,  0, -3,  0,      330,         0,
         2, -1,  2,  0,      327,         0,
         0,  2,  1,  0,     -323,      1165,
         1,  1, -1,  0,      299,         0,
         2,  0,  3,  0,      294,         0,
         2,  0, -1, -2,        0,      8752,
    };
}