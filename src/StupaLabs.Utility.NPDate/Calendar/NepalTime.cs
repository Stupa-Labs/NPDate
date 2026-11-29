using StupaLabs.Utility.NPDate.Astronomy;

namespace StupaLabs.Utility.NPDate.Calendar;

/// <summary>
/// Nepal Standard Time (UTC+5:45) conversion helpers.
/// </summary>
/// <remarks>
/// <para>
/// The Nepal almanac (Panchanga Nirnayak Samiti) defines every calendar boundary
/// in <b>Nepal Standard Time (NPT)</b>, not UTC. This class bridges the two.
/// </para>
/// <para>
/// <b>Historical caveat:</b> Nepal adopted UTC+5:45 in 1986. Before 1956 the country
/// used local mean time at Kathmandu (≈ UTC+5:41:16). We use UTC+5:45 uniformly
/// because (a) it matches every modern reference we validate against, and (b) the
/// ~3m44s difference only matters for Sankrantis within 4 minutes of midnight —
/// under 0.5% of all cases. A per-era offset is a future enhancement.
/// </para>
/// </remarks>
public static class NepalTime
{
    /// <summary>Nepal Standard Time offset (UTC+5:45) as a fraction of a day.</summary>
    public const double OffsetDays = 5.75 / 24.0;

    /// <summary>Adds the NPT offset to a UTC Julian Day, yielding a "Nepal JD" whose integer/fractional split corresponds to NPT civil time.</summary>
    public static JulianDay ToNepalJd(JulianDay utcJd) => new(utcJd.Value + OffsetDays);

    /// <summary>Converts a UTC Julian Day to the Nepal civil date (midnight-to-midnight NPT).</summary>
    public static DateOnly ToNepalDate(JulianDay utcJd) => ToNepalJd(utcJd).ToDateOnly();

    /// <summary>Converts a UTC Julian Day to a Nepal civil <see cref="DateTime"/> (Unspecified kind).</summary>
    public static DateTime ToNepalDateTime(JulianDay utcJd) => ToNepalJd(utcJd).ToDateTime();

    /// <summary>Converts a Nepal civil date (at midnight NPT) to a UTC Julian Day.</summary>
    public static JulianDay FromNepalDate(DateOnly nepalDate)
        => new(JulianDay.FromDateOnly(nepalDate).Value - OffsetDays);

    /// <summary>Converts a Nepal civil date-time to a UTC Julian Day.</summary>
    public static JulianDay FromNepalDateTime(DateTime nepalDateTime)
        => new(JulianDay.FromDateTime(nepalDateTime).Value - OffsetDays);
}