using System;
using System.Runtime.CompilerServices;
using StupaLabs.Utility.NPDate.Localization;

namespace StupaLabs.Utility.NPDate;

/// <summary>Span-based parsing for Bikram Sambat date and time values.</summary>
public static class NepaliDateTimeParsing
{
    /// <summary>Parses a date, throwing <see cref="FormatException"/> when it is invalid.</summary>
    public static NepaliDateTime Parse(string s) => Parse(s.AsSpan(), null);

    /// <summary>Parses a date, throwing <see cref="FormatException"/> when it is invalid.</summary>
    public static NepaliDateTime Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null)
        => TryParse(s, provider, out var value) ? value : throw new FormatException("Input is not a supported BS date/time.");

    /// <summary>Attempts to parse a date without allocating.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static bool TryParse(ReadOnlySpan<char> source, IFormatProvider? provider, out NepaliDateTime result)
    {
        result = default;
        if (source.Length > 256) return false;
        Span<char> normalized = stackalloc char[source.Length];
        for (int i = 0; i < source.Length; i++) normalized[i] = NepaliNumerals.FromDevanagari(source[i]);
        ReadOnlySpan<char> s = normalized.Trim();
        if (s.IsEmpty) return false;

        int year, month, day;
        bool numericDate = s.IndexOfAny('-', '/', '.') >= 0;
        int timeAt = numericDate ? s.IndexOfAny('T', ' ') : -1;
        ReadOnlySpan<char> date = timeAt < 0 ? s : s[..timeAt];
        ReadOnlySpan<char> time = timeAt < 0 ? default : s[(timeAt + 1)..];

        if (date.IndexOfAny('-', '/', '.') >= 0)
        {
            char sep = date.Contains('-') ? '-' : date.Contains('/') ? '/' : '.';
            int first = date.IndexOf(sep);
            int second = first < 0 ? -1 : date[(first + 1)..].IndexOf(sep);
            if (first <= 0 || second < 0) return false;
            second += first + 1;
            if (!TryInt(date[..first], out year) || !TryInt(date[(first + 1)..second], out month) || !TryInt(date[(second + 1)..], out day)) return false;
        }
        else
        {
            int p1 = date.IndexOf(' ');
            if (p1 <= 0) return false;
            ReadOnlySpan<char> a = date[..p1];
            ReadOnlySpan<char> rest = date[(p1 + 1)..].TrimStart();
            int p2 = rest.IndexOf(' ');
            if (p2 <= 0) return false;
            ReadOnlySpan<char> b = rest[..p2];
            ReadOnlySpan<char> c = rest[(p2 + 1)..].Trim();
            month = MonthNumber(b);
            if (month == 0) return false;
            if (a.Length <= 2)
            {
                if (!TryInt(a, out day) || !TryInt(c, out year)) return false;
            }
            else if (!TryInt(a, out year) || !TryInt(c, out day)) return false;
        }

        int hour = 0, minute = 0, secondValue = 0, fractionTicks = 0;
        if (!time.IsEmpty)
        {
            time = time.Trim();
            bool hasAmPm = false;
            bool isPm = false;
            int suffixStart = time.LastIndexOf(' ');
            if (suffixStart >= 0)
            {
                ReadOnlySpan<char> suffix = time[(suffixStart + 1)..];
                if (suffix.Equals("AM", StringComparison.OrdinalIgnoreCase)
                    || suffix.Equals("PM", StringComparison.OrdinalIgnoreCase))
                {
                    hasAmPm = true;
                    isPm = suffix.Equals("PM", StringComparison.OrdinalIgnoreCase);
                    time = time[..suffixStart].TrimEnd();
                }
            }
            int colon1 = time.IndexOf(':');
            int colon2 = colon1 < 0 ? -1 : time[(colon1 + 1)..].IndexOf(':');
            if (colon1 <= 0) return false;
            if (!TryInt(time[..colon1], out hour)) return false;
            if (colon2 < 0)
            {
                if (!TryInt(time[(colon1 + 1)..], out minute)) return false;
            }
            else
            {
                colon2 += colon1 + 1;
                if (!TryInt(time[(colon1 + 1)..colon2], out minute)) return false;
                ReadOnlySpan<char> sec = time[(colon2 + 1)..];
                int dot = sec.IndexOf('.');
                ReadOnlySpan<char> secPart = dot < 0 ? sec : sec[..dot];
                if (!TryInt(secPart, out secondValue)) return false;
                if (dot >= 0)
                {
                    ReadOnlySpan<char> fraction = sec[(dot + 1)..];
                    if (fraction.IsEmpty || fraction.Length > 7 || !TryInt(fraction, out int f)) return false;
                    for (int i = fraction.Length; i < 7; i++) f *= 10;
                    fractionTicks = f;
                }
            }
            if (minute >= 60 || secondValue >= 60) return false;
            if (hasAmPm)
            {
                if (hour < 1 || hour > 12) return false;
                hour %= 12;
                if (isPm) hour += 12;
            }
            else if (hour >= 24) return false;
        }

        try
        {
            long ticks = hour * TimeSpan.TicksPerHour + minute * TimeSpan.TicksPerMinute
                + secondValue * TimeSpan.TicksPerSecond + fractionTicks;
            result = new NepaliDateTime(year, month, day).AddTicks(ticks);
            return true;
        }
        catch (ArgumentOutOfRangeException) { return false; }
    }

    private static bool TryInt(ReadOnlySpan<char> s, out int value)
    {
        value = 0;
        if (s.IsEmpty) return false;
        foreach (char c in s)
        {
            if ((uint)(c - '0') > 9u) return false;
            int digit = c - '0';
            if (value > (int.MaxValue - digit) / 10) return false;
            value = value * 10 + digit;
        }
        return true;
    }

    private static int MonthNumber(ReadOnlySpan<char> name)
    {
        for (int month = 1; month <= 12; month++)
        {
            if (name.Equals(NepaliCalendarNames.GetMonthName(month).AsSpan(), StringComparison.OrdinalIgnoreCase)
                || name.Equals(NepaliCalendarNames.GetMonthName(month, true).AsSpan(), StringComparison.Ordinal)) return month;
            if (name.Equals(NepaliCalendarNames.GetMonthName(month, false, true).AsSpan(), StringComparison.OrdinalIgnoreCase)) return month;
        }
        return 0;
    }
}
