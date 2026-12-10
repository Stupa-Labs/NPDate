using System;
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using StupaLabs.Utility.NPDate.Calendar;
using StupaLabs.Utility.NPDate.Serialization;
using StupaLabs.Utility.NPDate.Localization;

namespace StupaLabs.Utility.NPDate;

/// <summary>
/// A Bikram Sambat date and time, spanning BS 369-01-01 through BS 3069-12-30.
/// All operations are zero-allocation; the fast paths (component access, AD↔BS conversion)
/// resolve through <see cref="BsLookupTable"/> in a single array read.
/// </summary>
[JsonConverter(typeof(NepaliDateTimeJsonConverter))]
public readonly struct NepaliDateTime
    : IEquatable<NepaliDateTime>, IComparable<NepaliDateTime>, ISpanFormattable, IParsable<NepaliDateTime>, ISpanParsable<NepaliDateTime>
{
    // ── storage ─────────────────────────────────────────────────
    private readonly int _bsDayNumber;   // 0 = BS 369-01-01
    private readonly long _timeTicks;     // 0 … TimeSpan.TicksPerDay - 1

    // ── static bounds ───────────────────────────────────────────
    /// <summary>BS 369-01-01 00:00 — the earliest supported date.</summary>
    public static NepaliDateTime MinValue => new(0, 0);

    /// <summary>The last day in the precomputed table, at 23:59:59.9999999. This is not guaranteed to be BS 3069-12-30 if the builder's astronomy produces an off-by-one for that month.</summary>
    public static NepaliDateTime MaxValue
        => new(BsLookupTable.TotalDays - 1, TimeSpan.TicksPerDay - 1);

    /// <summary>
    /// Current date and time in <b>Nepal Standard Time</b> (UTC+5:45).
    /// This is the correct default for BS because the calendar is defined by Nepal's civil date.
    /// </summary>
    public static NepaliDateTime Now
        => FromDateTime(DateTime.SpecifyKind(DateTime.UtcNow.AddHours(5.75), DateTimeKind.Unspecified));

    /// <summary>
    /// Current date in Nepal Standard Time, at midnight.
    /// Time-of-day components are always zero. Use <see cref="Now"/> for the current instant.
    /// </summary>
    public static NepaliDateTime Today
        => FromAdDate(DateOnly.FromDateTime(
               DateTime.SpecifyKind(DateTime.UtcNow.AddHours(5.75), DateTimeKind.Unspecified)));

    /// <summary>Current moment in Nepal Standard Time (UTC+5:45), wall-clock, <c>Kind = Unspecified</c>.</summary>
    public static NepaliDateTime NowInNepal
        => Now;

    /// <summary>Current moment using the process-local timezone. Only meaningful if the system is on NPT.</summary>
    public static NepaliDateTime NowSystemLocal
        => LocalNow;

    /// <summary>Current date and time in UTC, represented as a BS date and time.</summary>
    public static NepaliDateTime UtcNow
        => FromDateTime(DateTime.UtcNow);

    /// <summary>Current date and time in the machine's local timezone, represented as a BS date and time.</summary>
    public static NepaliDateTime LocalNow
        => FromDateTime(DateTime.Now);

    // ── public constructors ─────────────────────────────────────
    public NepaliDateTime(int bsYear, int bsMonth, int bsDay)
        : this(bsYear, bsMonth, bsDay, 0, 0, 0, 0) { }

    public NepaliDateTime(int bsYear, int bsMonth, int bsDay,
                          int hour, int minute, int second)
        : this(bsYear, bsMonth, bsDay, hour, minute, second, 0) { }

    public NepaliDateTime(int bsYear, int bsMonth, int bsDay,
                          int hour, int minute, int second, int millisecond)
    {
        if ((uint)hour >= 24)
            throw new ArgumentOutOfRangeException(nameof(hour), "Hour must be 0–23.");
        if ((uint)minute >= 60)
            throw new ArgumentOutOfRangeException(nameof(minute), "Minute must be 0–59.");
        if ((uint)second >= 60)
            throw new ArgumentOutOfRangeException(nameof(second), "Second must be 0–59.");
        if ((uint)millisecond >= 1000)
            throw new ArgumentOutOfRangeException(nameof(millisecond), "Millisecond must be 0–999.");

        int monthStart = BsLookupTable.GetMonthStartDayNumber(bsYear, bsMonth);
        int monthLength = BsLookupTable.GetMonthLength(bsYear, bsMonth);
        if (bsDay < 1 || bsDay > monthLength)
            throw new ArgumentOutOfRangeException(nameof(bsDay),
                $"Day must be 1–{monthLength} for BS {bsYear}-{bsMonth:D2}.");

        _bsDayNumber = monthStart + (bsDay - 1);
        _timeTicks = hour * TimeSpan.TicksPerHour
                     + minute * TimeSpan.TicksPerMinute
                     + second * TimeSpan.TicksPerSecond
                     + (long)millisecond * TimeSpan.TicksPerMillisecond;
    }

    // internal fast ctor — no validation, for BsLookupTable / arithmetic paths
    internal NepaliDateTime(int bsDayNumber, long timeTicks)
    {
        _bsDayNumber = bsDayNumber;
        _timeTicks = timeTicks;
    }

    // ── component access — single array read each ──────────────
    public int Year { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => BsLookupTable.GetYear(_bsDayNumber); }
    public int Month { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => BsLookupTable.GetMonth(_bsDayNumber); }
    public int Day { [MethodImpl(MethodImplOptions.AggressiveInlining)] get => BsLookupTable.GetDay(_bsDayNumber); }

    public int Hour => (int)(_timeTicks / TimeSpan.TicksPerHour);
    public int Minute => (int)(_timeTicks / TimeSpan.TicksPerMinute % 60);
    public int Second => (int)(_timeTicks / TimeSpan.TicksPerSecond % 60);
    public int Millisecond => (int)(_timeTicks / TimeSpan.TicksPerMillisecond % 1000);

    public TimeSpan TimeOfDay => new(_timeTicks);

    /// <summary>Gets Shrawan 1 of the fiscal year containing this date.</summary>
    public NepaliDateTime GetFiscalYearStart()
        => NepaliFiscalYear.FiscalYearStart(NepaliFiscalYear.GetFiscalYear(this));

    /// <summary>Gets the final day of Ashadh in the fiscal year containing this date.</summary>
    public NepaliDateTime GetFiscalYearEnd()
        => NepaliFiscalYear.FiscalYearEnd(NepaliFiscalYear.GetFiscalYear(this));

    /// <summary>Returns whether this date is Shrawan 1.</summary>
    public bool IsFiscalYearStart()
        => NepaliFiscalYear.IsFiscalYearStart(this);

    /// <summary>Returns whether this date is the final day of Ashadh.</summary>
    public bool IsFiscalYearEnd()
        => NepaliFiscalYear.IsFiscalYearEnd(this);

    /// <summary>Gets the fiscal quarter containing this date.</summary>
    public int GetFiscalQuarter()
        => NepaliFiscalYear.GetFiscalQuarter(this);

    /// <summary>
    /// Tithi (1–30) at sunrise on this BS date, per the Panchanga rule.
    /// 15 = Purnima, 30 = Amavasya.
    /// </summary>
    public int GetTithiAtSunrise()
    {
        var jd = Astronomy.JulianDay.FromDateOnly(ToAdDate());
        return Astronomy.TithiCalculator.TithiAtSunrise(jd);
    }

    /// <summary>True if this date is Purnima (full-moon day).</summary>
    public bool IsPurnima => GetTithiAtSunrise() == 15;

    /// <summary>True if this date is Amavasya (new-moon day).</summary>
    public bool IsAmavasya => GetTithiAtSunrise() == 30;

    public DayOfWeek DayOfWeek
    {
        get
        {
            int adDay = BsLookupTable.ToAdDayNumber(_bsDayNumber);
            int dow = (((adDay + 1) % 7) + 7) % 7; // AD day 0 (0001-01-01) was a Monday
            return (DayOfWeek)dow;
        }
    }

    /// <summary>BS day number — 0 for BS 369-01-01.</summary>
    public int BsDayNumber => _bsDayNumber;

    /// <summary>Total ticks since BS 369-01-01 00:00.</summary>
    public long Ticks => (long)_bsDayNumber * TimeSpan.TicksPerDay + _timeTicks;

    // ── conversions ─────────────────────────────────────────────
    public static NepaliDateTime FromAdDate(DateOnly adDate)
        => new(BsLookupTable.FromAdDayNumber(adDate.DayNumber), 0);

    public static NepaliDateTime FromDateTime(DateTime dateTime)
    {
        var adDate = DateOnly.FromDateTime(dateTime);
        return new NepaliDateTime(
            BsLookupTable.FromAdDayNumber(adDate.DayNumber),
            dateTime.TimeOfDay.Ticks);
    }

    public DateOnly ToAdDate()
        => DateOnly.FromDayNumber(BsLookupTable.ToAdDayNumber(_bsDayNumber));

    /// <summary>
    /// Returns the Nepal civil DateTime corresponding to this BS moment.
    /// <c>Kind = Unspecified</c>; value is NPT wall clock, not UTC.
    /// Use <see cref="NepalTime.FromNepalDateTime"/> if you need UT.
    /// </summary>
    public DateTime ToDateTime()
    {
        int adDay = BsLookupTable.ToAdDayNumber(_bsDayNumber);
        return new DateTime(
            (long)adDay * TimeSpan.TicksPerDay + _timeTicks,
            DateTimeKind.Unspecified);
    }

    // ── arithmetic ─────────────────────────────────────────────
    public NepaliDateTime AddDays(int days)
    {
        long newBsDay = (long)_bsDayNumber + days;
        if (newBsDay < 0 || newBsDay >= BsLookupTable.TotalDays)
            throw new ArgumentOutOfRangeException(nameof(days),
                "Result is outside the supported BS range.");
        return new NepaliDateTime((int)newBsDay, _timeTicks);
    }

    public NepaliDateTime AddMonths(int months)
    {
        BsLookupTable.GetYearMonthDay(_bsDayNumber, out int y, out int m, out int d);

        long totalMonths = (long)(y - BsLookupTable.MinBsYear) * 12 + (m - 1) + months;
        long newYearOff = totalMonths / 12;
        long newMonthIdx = totalMonths % 12;
        if (newMonthIdx < 0) { newMonthIdx += 12; newYearOff--; }

        long rawNewYear = (long)BsLookupTable.MinBsYear + newYearOff;
        if (rawNewYear < BsLookupTable.MinBsYear || rawNewYear > BsLookupTable.MaxBsYear)
            throw new ArgumentOutOfRangeException(nameof(months),
                "Result is outside the supported BS range.");

        int newYear = (int)rawNewYear;
        int newMonth = (int)newMonthIdx + 1;

        int newMonthLength = BsLookupTable.GetMonthLength(newYear, newMonth);
        int newDay = Math.Min(d, newMonthLength);

        return new NepaliDateTime(newYear, newMonth, newDay,
                                  Hour, Minute, Second, Millisecond);
    }

    public NepaliDateTime AddYears(int years)
        => AddMonths(checked(years * 12));

    public NepaliDateTime AddTicks(long ticks)
    {
        long dayDelta = Math.DivRem(ticks, TimeSpan.TicksPerDay, out long remTicks);
        long totalTimeTicks = _timeTicks + remTicks;

        if (totalTimeTicks >= TimeSpan.TicksPerDay)
        {
            totalTimeTicks -= TimeSpan.TicksPerDay;
            dayDelta++;
        }
        else if (totalTimeTicks < 0)
        {
            totalTimeTicks += TimeSpan.TicksPerDay;
            dayDelta--;
        }

        long newBsDay = (long)_bsDayNumber + dayDelta;
        if (newBsDay < 0 || newBsDay >= BsLookupTable.TotalDays)
            throw new ArgumentOutOfRangeException(nameof(ticks),
                "Result is outside the supported BS range.");

        return new NepaliDateTime((int)newBsDay, totalTimeTicks);
    }

    // ── equality / comparison ──────────────────────────────────
    public bool Equals(NepaliDateTime other)
        => _bsDayNumber == other._bsDayNumber && _timeTicks == other._timeTicks;

    public override bool Equals(object? obj)
        => obj is NepaliDateTime other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(_bsDayNumber, _timeTicks);

    public int CompareTo(NepaliDateTime other)
    {
        int c = _bsDayNumber.CompareTo(other._bsDayNumber);
        return c != 0 ? c : _timeTicks.CompareTo(other._timeTicks);
    }

    public static bool operator ==(NepaliDateTime a, NepaliDateTime b) => a.Equals(b);
    public static bool operator !=(NepaliDateTime a, NepaliDateTime b) => !a.Equals(b);
    public static bool operator <(NepaliDateTime a, NepaliDateTime b) => a.CompareTo(b) < 0;
    public static bool operator >(NepaliDateTime a, NepaliDateTime b) => a.CompareTo(b) > 0;
    public static bool operator <=(NepaliDateTime a, NepaliDateTime b) => a.CompareTo(b) <= 0;
    public static bool operator >=(NepaliDateTime a, NepaliDateTime b) => a.CompareTo(b) >= 0;

    // ── formatting (basic; full token support lands in Step 8) ─
    public override string ToString()
        => ToString(NepaliDateTimeFormatter.DefaultFormat, null);
    // TODO (v0.2.0): consider default "yyyy-MM-dd HH:mm:ss" to match DateTime.
    // Deferred to preserve backward compatibility with v0.1.0-alpha.

    public string ToString(string? format)
        => ToString(format, null);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        ReadOnlySpan<char> fmt = format.AsSpan();

        Span<char> stackBuf = stackalloc char[128];
        if (TryFormat(stackBuf, out int written, fmt, formatProvider))
            return new string(stackBuf[..written]);

        int size = 256;
        while (true)
        {
            char[] rented = ArrayPool<char>.Shared.Rent(size);
            try
            {
                if (TryFormat(rented, out written, fmt, formatProvider))
                    return new string(rented, 0, written);
            }
            finally
            {
                ArrayPool<char>.Shared.Return(rented);
            }

            size = checked(size * 2);
        }
    }

    string IFormattable.ToString(string? format, IFormatProvider? formatProvider)
        => ToString(format, formatProvider);

    public static NepaliDateTime Parse(string s) => NepaliDateTimeParsing.Parse(s);
    public static NepaliDateTime Parse(string s, IFormatProvider? provider) => NepaliDateTimeParsing.Parse(s.AsSpan(), provider);
    public static NepaliDateTime Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => NepaliDateTimeParsing.Parse(s, provider);
    public static bool TryParse(string? s, out NepaliDateTime result) => NepaliDateTimeParsing.TryParse(s.AsSpan(), null, out result);
    public static bool TryParse(string? s, IFormatProvider? provider, out NepaliDateTime result) => NepaliDateTimeParsing.TryParse(s.AsSpan(), provider, out result);
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out NepaliDateTime result) => NepaliDateTimeParsing.TryParse(s, provider, out result);
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public bool TryFormat(Span<char> destination, out int charsWritten,
                          ReadOnlySpan<char> format = default,
                          IFormatProvider? provider = null)
        => NepaliDateTimeFormatter.TryFormat(this, destination, out charsWritten, format);

    /// <summary>Formats this instance using Devanagari numerals and Nepali month/day names.</summary>
    public string ToNepaliString()
        => ToString("yyyy MMMM ddN");

    /// <summary>Formats with the given <paramref name="format"/> using Devanagari numerals and Nepali names.</summary>
    public string ToNepaliString(string format)
        => ToString(format.TrimEnd() + "N");

    // ── convenience name helpers ───────────────────────────────
    public string GetMonthName(bool nepali = false, bool abbreviated = false)
        => NepaliCalendarNames.GetMonthName(Month, nepali, abbreviated);

    public string GetDayName(bool nepali = false, bool abbreviated = false)
        => NepaliCalendarNames.GetDayName(DayOfWeek, nepali, abbreviated);
}
