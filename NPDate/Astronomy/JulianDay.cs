using System;
using System.Runtime.CompilerServices;

namespace StupaLabs.Utility.NPDate.Astronomy;

/// <summary>
/// A Julian Day (JD) value — the universal continuous time scale used in astronomy.
/// The epoch JD 0.0 corresponds to −4712 January 1.5 (Julian calendar), noon UT.
/// J2000.0 = JD 2451545.0 = 2000 January 1.5 (Gregorian), noon UT.
/// </summary>
/// <remarks>
/// Algorithms follow Jean Meeus, <i>Astronomical Algorithms</i>, 2nd ed., Chapter 7.
/// Gregorian dates use the proleptic Gregorian calendar (which matches .NET <see cref="DateOnly"/>).
/// Dates before 1582-10-15 are interpreted as <b>Julian calendar</b> when converting back to
/// calendar form — this is the astronomical convention and matters for historical calculations.
/// </remarks>
public readonly struct JulianDay : IEquatable<JulianDay>, IComparable<JulianDay>
{
    /// <summary>J2000.0 epoch: 2000-01-01 12:00 UT, JD = 2451545.0.</summary>
    public static readonly JulianDay J2000 = new(2451545.0);

    /// <summary>Unix epoch: 1970-01-01 00:00 UT, JD = 2440587.5.</summary>
    public static readonly JulianDay UnixEpoch = new(2440587.5);

    /// <summary>The JD value.</summary>
    public double Value { get; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public JulianDay(double value) => Value = value;

    // ────────────────────────────────────────────────────────────────
    //  Gregorian / Julian  ➜  JD     (forward conversions)
    // ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Converts a proleptic Gregorian calendar date (with fractional day) to JD.
    /// Meeus, eq. 7.1.
    /// </summary>
    /// <param name="year">Astronomical year (can be negative: 0 = 1 BC, −1 = 2 BC, …).</param>
    /// <param name="month">1–12.</param>
    /// <param name="day">Integer part = day-of-month; fraction = time of day (0.0 = midnight).</param>
    public static double FromGregorianToJd(int year, int month, double day)
    {
        if (month <= 2) { year -= 1; month += 12; }
        int a = year / 100;
        int b = 2 - a + (a / 4);
        return Math.Floor(365.25 * (year + 4716))
             + Math.Floor(30.6001 * (month + 1))
             + day + b - 1524.5;
    }

    /// <summary>
    /// Converts a Julian calendar date (with fractional day) to JD.
    /// Use this for historical dates before 1582-10-15.
    /// </summary>
    public static double FromJulianToJd(int year, int month, double day)
    {
        if (month <= 2) { year -= 1; month += 12; }
        return Math.Floor(365.25 * (year + 4716))
             + Math.Floor(30.6001 * (month + 1))
             + day - 1524.5;
    }

    /// <summary>Converts a <see cref="DateOnly"/> (proleptic Gregorian) to JD at midnight UT.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static JulianDay FromDateOnly(DateOnly date)
    => new(FromGregorianToJd(date.Year, date.Month, date.Day));   // day is int → implicitly double

    /// <summary>Converts a <see cref="DateTime"/> (treated as UT) to JD.</summary>
    public static JulianDay FromDateTime(DateTime dateTime)
    {
        double fractionOfDay =
            (dateTime.Hour
             + dateTime.Minute / 60.0
             + dateTime.Second / 3600.0
             + dateTime.Millisecond / 3_600_000.0) / 24.0;

        // day + fraction  →  e.g. 17 + 0.6077 = 17.6077  (Meeus treats day as double)
        return new(FromGregorianToJd(dateTime.Year, dateTime.Month, dateTime.Day + fractionOfDay));
    }

    // ────────────────────────────────────────────────────────────────
    //  JD  ➜  Gregorian / Julian     (reverse conversions)
    // ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Converts this JD to a calendar date. Meeus, eq. 7.2.
    /// Returns <b>Gregorian</b> for JD ≥ 2299160.5 (1582-10-15), otherwise <b>Julian</b>.
    /// </summary>
    /// <param name="year">Astronomical year (can be negative).</param>
    /// <param name="month">1–12.</param>
    /// <param name="day">Day-of-month including fraction (e.g. 4.81 = Oct 4, 19:26 UT).</param>
    /// <param name="isGregorian">True if the result is Gregorian, false if Julian.</param>
    public void ToCalendar(out int year, out int month, out double day, out bool isGregorian)
    {
        double z = Math.Floor(Value + 0.5);
        double f = Value + 0.5 - z;

        double a;
        if (z < 2299161.0)
        {
            a = z;
            isGregorian = false;
        }
        else
        {
            double alpha = Math.Floor((z - 1867216.25) / 36524.25);
            a = z + 1.0 + alpha - Math.Floor(alpha / 4.0);
            isGregorian = true;
        }

        double b = a + 1524.0;
        double c = Math.Floor((b - 122.1) / 365.25);
        double d = Math.Floor(365.25 * c);
        double e = Math.Floor((b - d) / 30.6001);

        day = b - d - Math.Floor(30.6001 * e) + f;
        month = (int)(e < 14.0 ? e - 1.0 : e - 13.0);
        year = (int)(month > 2 ? c - 4716.0 : c - 4715.0);
    }
    /// <summary>
    /// Reverse of <see cref="FromGregorianToJd"/>: always applies the Gregorian correction
    /// (no Julian fallback), so it is valid for any year and matches the semantics of
    /// .NET <see cref="DateOnly"/> and <see cref="DateTime"/>, which are proleptic Gregorian.
    /// </summary>
    private void ToProlepticGregorian(out int year, out int month, out double day)
    {
        double z = Math.Floor(Value + 0.5);
        double f = Value + 0.5 - z;

        double alpha = Math.Floor((z - 1867216.25) / 36524.25);
        double a = z + 1.0 + alpha - Math.Floor(alpha / 4.0);

        double b = a + 1524.0;
        double c = Math.Floor((b - 122.1) / 365.25);
        double d = Math.Floor(365.25 * c);
        double e = Math.Floor((b - d) / 30.6001);

        day = b - d - Math.Floor(30.6001 * e) + f;
        month = (int)(e < 14.0 ? e - 1.0 : e - 13.0);
        year = (int)(month > 2 ? c - 4716.0 : c - 4715.0);
    }

    /// <summary>
    /// Converts this JD to a proleptic Gregorian <see cref="DateOnly"/> (time truncated).
    /// Throws if the resulting year is outside <see cref="DateOnly.MinValue"/>..<see cref="DateOnly.MaxValue"/>.
    /// </summary>
    public DateOnly ToDateOnly()
    {
        ToProlepticGregorian(out int year, out int month, out double day);
        int integerDay = (int)Math.Floor(day + 1e-6);   // epsilon absorbs FP noise near midnight
        return new DateOnly(year, month, integerDay);
    }

    /// <summary>Converts this JD to a <see cref="DateTime"/> (UT, unspecified kind).</summary>
    public DateTime ToDateTime()
    {
        ToProlepticGregorian(out int year, out int month, out double day);

        int integerDay = (int)Math.Floor(day + 1e-6);
        double fraction = (day - Math.Floor(day + 1e-6)) * 24.0;

        // Guard against −1e-6 drift around midnight
        if (fraction < 0) { fraction += 24.0; integerDay--; }

        int hour = (int)Math.Floor(fraction);
        double rem = (fraction - hour) * 60.0;
        int minute = (int)Math.Floor(rem);
        rem = (rem - minute) * 60.0;
        int second = (int)Math.Floor(rem);
        int ms = (int)Math.Round((rem - second) * 1000.0);

        if (ms >= 1000) { ms -= 1000; second += 1; }
        if (second >= 60) { second -= 60; minute += 1; }
        if (minute >= 60) { minute -= 60; hour += 1; }
        if (hour >= 24) { hour -= 24; integerDay += 1; }   // new
        if (hour < 0) { hour += 24; integerDay -= 1; }   // new

        // DateTime ctor tolerates day=0 or day=32 (rolls month/year) — no extra work needed
        return new DateTime(year, month, integerDay, hour, minute, second, ms,
                            DateTimeKind.Unspecified);
    }

    // ────────────────────────────────────────────────────────────────
    //  Arithmetic & comparison
    // ────────────────────────────────────────────────────────────────

    public static JulianDay operator +(JulianDay jd, double days) => new(jd.Value + days);
    public static JulianDay operator -(JulianDay jd, double days) => new(jd.Value - days);
    public static double operator -(JulianDay a, JulianDay b) => a.Value - b.Value;

    public static bool operator <(JulianDay a, JulianDay b) => a.Value < b.Value;
    public static bool operator >(JulianDay a, JulianDay b) => a.Value > b.Value;
    public static bool operator <=(JulianDay a, JulianDay b) => a.Value <= b.Value;
    public static bool operator >=(JulianDay a, JulianDay b) => a.Value >= b.Value;
    public static bool operator ==(JulianDay a, JulianDay b) => a.Value == b.Value;
    public static bool operator !=(JulianDay a, JulianDay b) => a.Value != b.Value;

    public bool Equals(JulianDay other) => Value.Equals(other.Value);
    public override bool Equals(object? obj) => obj is JulianDay jd && Equals(jd);
    public override int GetHashCode() => Value.GetHashCode();
    public int CompareTo(JulianDay other) => Value.CompareTo(other.Value);
    public override string ToString() => $"JD {Value:F5}";
}