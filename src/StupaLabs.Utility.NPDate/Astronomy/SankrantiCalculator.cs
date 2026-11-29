using System;

namespace StupaLabs.Utility.NPDate.Astronomy;

/// <summary>
/// Determines the moment of a Sankranti — the Sun's entry into a sidereal zodiac sign.
/// This is the astronomical primitive that defines Bikram Sambat month boundaries.
/// </summary>
/// <remarks>
/// <para>
/// BS is a <b>solar sidereal</b> calendar: Baishakh 1 begins on the civil day when the Sun
/// crosses sidereal 0° (Mesha / Aries), Jestha 1 at 30° (Vrishabha / Taurus), …, Chaitra 1
/// at 330° (Meena / Pisces). Determining these moments is what lets us build a lookup
/// table across BS 369–3069 without relying on pre-recorded month lengths.
/// </para>
/// <para>
/// <b>Ayanamsa:</b> We use the Lahiri (Chitrapaksha) ayanamsa. It agrees with the
/// traditional Surya-Siddhanta "zero ayanamsa" epoch to within the accuracy of either
/// model over the BS range, and is what modern Nepali panchangas use in practice.
/// A pluggable ayanamsa interface can be added in a future release without changing
/// callers of this class.
/// </para>
/// <para>
/// <b>Side-real vs tropical:</b> <see cref="SolarCalculator.TrueLongitude"/> returns
/// tropical (sayana) longitude. Sidereal (nirayana) = tropical − ayanamsa. Only the
/// sidereal quantity is meaningful for Sankranti.
/// </para>
/// </remarks>
public static class SankrantiCalculator
{
    /// <summary>Vedic sign names (index 0 = Mesha / Aries).</summary>
    public static readonly string[] VedicsignNames =
    {
        "Mesha", "Vrishabha", "Mithuna", "Karka",
        "Simha", "Kanya", "Tula", "Vrishchika",
        "Dhanu", "Makara", "Kumbha", "Meena"
    };

    /// <summary>Western sign names (index 0 = Aries).</summary>
    public static readonly string[] WesternSignNames =
    {
        "Aries", "Taurus", "Gemini", "Cancer",
        "Leo", "Virgo", "Libra", "Scorpio",
        "Sagittarius", "Capricorn", "Aquarius", "Pisces"
    };

    // ─────────────────────────────────────────────────────────────
    //  Ayanamsa
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Lahiri (Chitrapaksha) ayanamsa in degrees, referred to the mean equinox of date.
    /// </summary>
    /// <remarks>
    /// Polynomial fit to Swiss Ephemeris output, valid over ±2000 years from J2000 with
    /// residual error &lt; 0.001° — an order of magnitude smaller than our solar accuracy.
    /// </remarks>
    public static double LahiriAyanamsa(JulianDay jd)
    {
        double t = SolarCalculator.JulianCenturies(jd);
        return 23.853 + 1.3972 * t + 0.000309 * t * t;
    }

    // ─────────────────────────────────────────────────────────────
    //  Sidereal longitude
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Sun's sidereal (nirayana) longitude, 0–360°, referred to the fixed zodiac.
    /// This is the quantity whose crossings of 30°k define the BS months.
    /// </summary>
    public static double SiderealLongitude(JulianDay jd)
        => SolarCalculator.NormalizeDegrees(
               SolarCalculator.TrueLongitude(jd) - LahiriAyanamsa(jd));

    // ─────────────────────────────────────────────────────────────
    //  Newton–Raphson solver
    // ─────────────────────────────────────────────────────────────

    /// <summary>Signed angular difference <c>a − b</c> wrapped to <c>(−180, +180]</c>.</summary>
    private static double AngleDiff(double a, double b)
    {
        double d = (a - b) % 360.0;
        if (d > 180.0) d -= 360.0;
        if (d < -180.0) d += 360.0;
        return d;
    }

    /// <summary>
    /// Finds the JD at which the Sun's <b>tropical</b> longitude crosses <paramref name="targetLongitude"/>.
    /// Exposed for testing against Meeus and for equinox / solstice work.
    /// </summary>
    /// <param name="targetLongitude">0–360°. 0° = March equinox, 90° = June solstice, …</param>
    /// <param name="guess">Initial JD. Must be within ~90° (≈ 3 months) of the true crossing.</param>
    /// <param name="maxIter">Maximum number of solver iterations.</param>
    /// <param name="tol">Angular convergence tolerance in degrees.</param>
    public static JulianDay FindTropicalCrossing(
        double targetLongitude, JulianDay guess, int maxIter = 20, double tol = 1e-8)
    {
        JulianDay jd = guess;
        for (int i = 0; i < maxIter; i++)
        {
            double current = SolarCalculator.TrueLongitude(jd);
            double diff = AngleDiff(current, targetLongitude);
            if (Math.Abs(diff) < tol) break;

            double plus = SolarCalculator.TrueLongitude(jd + 0.01);
            double minus = SolarCalculator.TrueLongitude(jd - 0.01);
            double rate = AngleDiff(plus, minus) / 0.02;   // ≈ 0.985°/day
            if (Math.Abs(rate) < 0.5) rate = 0.9856;

            jd -= diff / rate;
        }
        return jd;
    }

    /// <summary>Same as <see cref="FindTropicalCrossing"/> but uses the apparent longitude.</summary>
    public static JulianDay FindApparentCrossing(
        double targetLongitude, JulianDay guess, int maxIter = 20, double tol = 1e-8)
    {
        JulianDay jd = guess;
        for (int i = 0; i < maxIter; i++)
        {
            double current = SolarCalculator.ApparentLongitude(jd);
            double diff = AngleDiff(current, targetLongitude);
            if (Math.Abs(diff) < tol) break;

            double plus = SolarCalculator.ApparentLongitude(jd + 0.01);
            double minus = SolarCalculator.ApparentLongitude(jd - 0.01);
            double rate = AngleDiff(plus, minus) / 0.02;
            if (Math.Abs(rate) < 0.5) rate = 0.9856;

            jd -= diff / rate;
        }
        return jd;
    }

    /// <summary>Finds the JD at which the Sun's <b>sidereal</b> longitude crosses <paramref name="targetSidereal"/>.</summary>
    public static JulianDay FindSiderealCrossing(
        double targetSidereal, JulianDay guess, int maxIter = 20, double tol = 1e-8)
    {
        JulianDay jd = guess;
        for (int i = 0; i < maxIter; i++)
        {
            double current = SiderealLongitude(jd);
            double diff = AngleDiff(current, targetSidereal);
            if (Math.Abs(diff) < tol) break;

            double plus = SiderealLongitude(jd + 0.01);
            double minus = SiderealLongitude(jd - 0.01);
            double rate = AngleDiff(plus, minus) / 0.02;
            if (Math.Abs(rate) < 0.5) rate = 0.9856;

            jd -= diff / rate;
        }
        return jd;
    }

    // ─────────────────────────────────────────────────────────────
    //  High-level: Find a Sankranti for a BS year
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Finds the JD of the Sankranti that opens <paramref name="signIndex"/>'s month
    /// in the given Bikram Sambat year.
    /// </summary>
    /// <param name="signIndex">0 = Mesha (Baishakh 1), 1 = Vrishabha (Jestha 1), …, 11 = Meena (Chaitra 1).</param>
    /// <param name="bsYear">BS year, e.g. 2082.</param>
    public static JulianDay FindSankranti(int signIndex, int bsYear)
    {
        if (signIndex < 0 || signIndex > 11)
            throw new ArgumentOutOfRangeException(nameof(signIndex),
                "Sign index must be 0–11.");

        // Approximate AD year: Baishakh–Poush fall in year (BS − 57), Magh–Chaitra in (BS − 56).
        int yearAd = bsYear - 57 + (signIndex >= 9 ? 1 : 0);

        // Approximate AD month: sign 0 → April, 1 → May, …, 9 → January, 11 → March.
        int monthAd = ((signIndex + 3) % 12) + 1;   // 0→4(Apr), 9→1(Jan), 11→3(Mar)

        // Mid-month guess — true Sankranti is always within ±2 days of the 15th.
        double jdGuess = JulianDay.FromGregorianToJd(yearAd, monthAd, 15.0);
        double targetSidereal = signIndex * 30.0;

        return FindSiderealCrossing(targetSidereal, new JulianDay(jdGuess));
    }

    /// <summary>
    /// Convenience wrapper: find the Sankranti that opens BS month <paramref name="bsMonth"/>
    /// (1 = Baishakh, …, 12 = Chaitra) in <paramref name="bsYear"/>.
    /// </summary>
    public static JulianDay FindMonthStartSankranti(int bsYear, int bsMonth)
    {
        if (bsMonth < 1 || bsMonth > 12)
            throw new ArgumentOutOfRangeException(nameof(bsMonth), "BS month must be 1–12.");
        return FindSankranti(bsMonth - 1, bsYear);
    }

}
