using System;

namespace StupaLabs.Utility.NPDate.Astronomy;

/// <summary>
/// Calculates the Vedic Tithi (lunar day) from the Moon–Sun elongation.
/// 30 tithis per synodic month: 1–15 Shukla Paksha (waxing), 16–30 Krishna Paksha (waning).
/// </summary>
/// <remarks>
/// Each tithi spans 12° of Moon–Sun elongation. Because the Moon's angular speed
/// varies between 11.8°/day (apogee) and 15.4°/day (perigee), tithi durations range
/// from ~19 to ~26 hours. This is why tithi can never be computed from a lookup
/// table alone — it's an *angular* duration, not a civil one.
/// </remarks>
public static class TithiCalculator
{
    private static readonly string[] EnglishNames =
    {
        "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami",
        "Shashthi", "Saptami", "Ashtami", "Navami", "Dashami",
        "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Purnima",
        "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami",
        "Shashthi", "Saptami", "Ashtami", "Navami", "Dashami",
        "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Amavasya"
    };

    private static readonly string[] NepaliNames =
    {
        "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पञ्चमी",
        "षष्ठी", "सप्तमी", "अष्टमी", "नवमी", "दशमी",
        "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "पूर्णिमा",
        "प्रतिपदा", "द्वितीया", "तृतीया", "चतुर्थी", "पञ्चमी",
        "षष्ठी", "सप्तमी", "अष्टमी", "नवमी", "दशमी",
        "एकादशी", "द्वादशी", "त्रयोदशी", "चतुर्दशी", "औंसी"
    };

    /// <summary>Moon–Sun elongation in degrees (0–360). 0 = new moon, 180 = full moon.</summary>
    public static double Elongation(JulianDay jd)
        => LunarCalculator.MoonSunElongation(jd);

    /// <summary>Tithi number 1–30 (1 = Shukla Pratipada, 15 = Purnima, 16 = Krishna Pratipada, 30 = Amavasya).</summary>
    public static int TithiNumber(JulianDay jd)
        => (int)(Elongation(jd) / 12.0) + 1;

    /// <summary>"Shukla" (waxing) or "Krishna" (waning).</summary>
    public static string Paksha(int tithiNumber)
        => tithiNumber <= 15 ? "Shukla" : "Krishna";

    public static string Name(int tithiNumber, bool nepali = false)
    {
        if (tithiNumber < 1 || tithiNumber > 30)
            throw new ArgumentOutOfRangeException(nameof(tithiNumber),
                "Tithi number must be 1–30.");
        return (nepali ? NepaliNames : EnglishNames)[tithiNumber - 1];
    }

    /// <summary>
    /// Tithi active at sunrise on the civil day containing <paramref name="jdCivilDay"/>
    /// — the traditional Panchanga rule for what a panchanga reports as "today's tithi".
    /// </summary>
    public static int TithiAtSunrise(JulianDay jdCivilDay,
                                     double latitude = SunriseCalculator.KathmanduLatitude,
                                     double longitude = SunriseCalculator.KathmanduLongitude)
    {
        var sunrise = SunriseCalculator.Sunrise(jdCivilDay, latitude, longitude);
        return TithiNumber(sunrise);
    }
}