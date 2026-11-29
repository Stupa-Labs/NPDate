using System;
using System.Runtime.CompilerServices;

namespace StupaLabs.Utility.NPDate.Localization;

/// <summary>
/// Token-based formatter for <see cref="NepaliDateTime"/>.
/// </summary>
/// <remarks>
/// Supported tokens (match longest first):
/// <list type="bullet">
/// <item><c>yyyy</c> — 4-digit year; <c>yy</c> — 2-digit year</item>
/// <item><c>MMMM</c> — full month name; <c>MMM</c> — abbreviated; <c>MM</c> — 2-digit; <c>M</c> — 1-digit</item>
/// <item><c>dddd</c> — full weekday; <c>ddd</c> — abbreviated; <c>dd</c> — 2-digit; <c>d</c> — 1-digit</item>
/// <item><c>HH</c>/<c>H</c> — 24-hour; <c>hh</c>/<c>h</c> — 12-hour</item>
/// <item><c>mm</c>/<c>m</c> — minute; <c>ss</c>/<c>s</c> — second; <c>tt</c> — AM/PM</item>
/// <item><c>f</c> through <c>fffffff</c> — fractional second digits</item>
/// <item><c>N</c> — flag: switches everything to Devanagari + Nepali names (not output)</item>
/// <item><c>\c</c> — literal character <c>c</c></item>
/// </list>
/// </remarks>
public static class NepaliDateTimeFormatter
{
    public const string DefaultFormat = "yyyy-MM-dd";
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static bool TryFormat(NepaliDateTime dt, Span<char> destination,
                                 out int charsWritten, ReadOnlySpan<char> format)
    {
        if (format.IsEmpty) format = DefaultFormat.AsSpan();

        // Scan for the N flag, respecting escapes
        bool devanagari = false;
        for (int i = 0; i < format.Length; i++)
        {
            if (format[i] == '\\' && i + 1 < format.Length) { i++; continue; }
            if (format[i] == 'N') { devanagari = true; break; }
        }

        int pos = 0;
        int fi = 0;
        Span<char> dst = destination;

        while (fi < format.Length)
        {
            char c = format[fi];

            // Escape
            if (c == '\\')
            {
                fi++;
                if (fi >= format.Length)
                {
                    if (pos >= dst.Length) goto fail;
                    dst[pos++] = '\\';
                    continue;
                }
                if (pos >= dst.Length) goto fail;
                dst[pos++] = format[fi++];
                continue;
            }

            ReadOnlySpan<char> rest = format.Slice(fi);

            switch (c)
            {
                case 'y':
                    if (rest.StartsWith("yyyy"))
                    {
                        if (!TryWriteInt(dst, ref pos, dt.Year, 4, devanagari)) goto fail;
                        fi += 4;
                    }
                    else if (rest.StartsWith("yy"))
                    {
                        if (!TryWriteInt(dst, ref pos, dt.Year % 100, 2, devanagari)) goto fail;
                        fi += 2;
                    }
                    else
                    {
                        // single 'y' isn't a token — emit as literal
                        if (pos >= dst.Length) goto fail;
                        dst[pos++] = format[fi++];
                    }
                    break;

                case 'M':
                    if (rest.StartsWith("MMMM")) { if (!TryWriteStr(dst, ref pos, NepaliCalendarNames.GetMonthName(dt.Month, devanagari, false))) goto fail; fi += 4; }
                    else if (rest.StartsWith("MMM")) { if (!TryWriteStr(dst, ref pos, NepaliCalendarNames.GetMonthName(dt.Month, devanagari, true))) goto fail; fi += 3; }
                    else if (rest.StartsWith("MM")) { if (!TryWriteInt(dst, ref pos, dt.Month, 2, devanagari)) goto fail; fi += 2; }
                    else { if (!TryWriteInt(dst, ref pos, dt.Month, 1, devanagari)) goto fail; fi += 1; }
                    break;

                case 'd':
                    if (rest.StartsWith("dddd")) { if (!TryWriteStr(dst, ref pos, NepaliCalendarNames.GetDayName(dt.DayOfWeek, devanagari, false))) goto fail; fi += 4; }
                    else if (rest.StartsWith("ddd")) { if (!TryWriteStr(dst, ref pos, NepaliCalendarNames.GetDayName(dt.DayOfWeek, devanagari, true))) goto fail; fi += 3; }
                    else if (rest.StartsWith("dd")) { if (!TryWriteInt(dst, ref pos, dt.Day, 2, devanagari)) goto fail; fi += 2; }
                    else { if (!TryWriteInt(dst, ref pos, dt.Day, 1, devanagari)) goto fail; fi += 1; }
                    break;

                case 'H':
                    if (rest.StartsWith("HH")) { if (!TryWriteInt(dst, ref pos, dt.Hour, 2, devanagari)) goto fail; fi += 2; }
                    else { if (!TryWriteInt(dst, ref pos, dt.Hour, 1, devanagari)) goto fail; fi += 1; }
                    break;

                case 'h':
                    {
                        int h12 = dt.Hour % 12; if (h12 == 0) h12 = 12;
                        if (rest.StartsWith("hh")) { if (!TryWriteInt(dst, ref pos, h12, 2, devanagari)) goto fail; fi += 2; }
                        else { if (!TryWriteInt(dst, ref pos, h12, 1, devanagari)) goto fail; fi += 1; }
                    }
                    break;

                case 'm':
                    if (rest.StartsWith("mm")) { if (!TryWriteInt(dst, ref pos, dt.Minute, 2, devanagari)) goto fail; fi += 2; }
                    else { if (!TryWriteInt(dst, ref pos, dt.Minute, 1, devanagari)) goto fail; fi += 1; }
                    break;

                case 's':
                    if (rest.StartsWith("ss")) { if (!TryWriteInt(dst, ref pos, dt.Second, 2, devanagari)) goto fail; fi += 2; }
                    else { if (!TryWriteInt(dst, ref pos, dt.Second, 1, devanagari)) goto fail; fi += 1; }
                    break;

                case 'f':
                    {
                        int digits = 1;
                        while (digits < 7 && digits < rest.Length && rest[digits] == 'f') digits++;
                        long fraction = dt.TimeOfDay.Ticks % TimeSpan.TicksPerSecond;
                        for (int i = digits; i < 7; i++) fraction /= 10;
                        if (!TryWriteInt(dst, ref pos, (int)fraction, digits, devanagari)) goto fail;
                        fi += digits;
                    }
                    break;

                case 't':
                    if (rest.StartsWith("tt"))
                    {
                        string amPm = dt.Hour < 12
                            ? (devanagari ? "पूर्वाह्न" : "AM")
                            : (devanagari ? "अपराह्न" : "PM");
                        if (!TryWriteStr(dst, ref pos, amPm)) goto fail;
                        fi += 2;
                    }
                    else goto literal;
                    break;

                case 'N':
                    fi++;
                    break;

                default:
                    goto literal;
            }
            continue;

        literal:
            if (pos >= dst.Length) goto fail;
            dst[pos++] = format[fi++];
        }

        charsWritten = pos;
        return true;

    fail:
        charsWritten = 0;
        return false;
    }

    // ─────────────────────────────────────────────────────────────
    //  Writers
    // ─────────────────────────────────────────────────────────────

    private static bool TryWriteInt(Span<char> dst, ref int pos, int value, int minDigits, bool devanagari)
    {
        if (value < 0) return false;   // not supported; all call sites pass non-negative
        int digits = 1;
        int t = value;
        while (t >= 10) { t /= 10; digits++; }
        if (digits < minDigits) digits = minDigits;

        if (pos + digits > dst.Length) return false;

        int p = pos + digits - 1;
        int v = value;
        int baseDigit = devanagari ? 0x0966 : '0';
        while (p >= pos)
        {
            dst[p--] = (char)(baseDigit + (v % 10));
            v /= 10;
        }
        pos += digits;
        return true;
    }

    private static bool TryWriteStr(Span<char> dst, ref int pos, string s)
    {
        if (pos + s.Length > dst.Length) return false;
        s.AsSpan().CopyTo(dst.Slice(pos));
        pos += s.Length;
        return true;
    }
}
