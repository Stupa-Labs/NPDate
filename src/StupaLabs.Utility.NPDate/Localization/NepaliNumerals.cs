using System;
using System.Runtime.CompilerServices;

namespace StupaLabs.Utility.NPDate.Localization;

/// <summary>
/// Bidirectional conversion between ASCII digits (0-9) and Devanagari digits (०-९,
/// U+0966–U+096F), with span-based zero-allocation formatting and parsing.
/// </summary>
public static class NepaliNumerals
{
    // Devanagari '०' is U+0966. ASCII '0' is U+0030. Delta = 0x0936.
    private const int DevanagariZero = 0x0966;
    private const int AsciiZero = 0x0030;
    private const int Offset = DevanagariZero - AsciiZero;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static char ToDevanagari(char asciiDigit)
        => (uint)(asciiDigit - '0') <= 9u ? (char)(asciiDigit + Offset) : asciiDigit;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static char FromDevanagari(char devDigit)
        => (uint)(devDigit - '\u0966') <= 9u ? (char)(devDigit - Offset) : devDigit;

    /// <summary>Converts an integer to a Devanagari-digit string (allocates).</summary>
    public static string ToDevanagari(long value)
    {
        Span<char> buf = stackalloc char[20];
        return TryFormat(value, buf, out int n) ? new string(buf[..n]) : string.Empty;
    }

    /// <summary>Converts all ASCII digits in <paramref name="input"/> to Devanagari. Non-digits pass through.</summary>
    public static string ToDevanagari(string input)
    {
        Span<char> buf = stackalloc char[input.Length];
        for (int i = 0; i < input.Length; i++) buf[i] = ToDevanagari(input[i]);
        return new string(buf);
    }

    /// <summary>
    /// Writes <paramref name="value"/> to <paramref name="destination"/> using Devanagari
    /// (or ASCII if <paramref name="devanagari"/> is false) digits. Zero allocation.
    /// </summary>
    public static bool TryFormat(long value, Span<char> destination, out int charsWritten,
                                 bool devanagari = true)
    {
        int start = 0;
        long v = value;
        if (v < 0)
        {
            if (destination.Length < 1) { charsWritten = 0; return false; }
            destination[0] = '-';
            start = 1;
            v = -v;
        }

        int digits = 1;
        long t = v;
        while (t >= 10) { t /= 10; digits++; }

        if (start + digits > destination.Length) { charsWritten = 0; return false; }

        int p = start + digits - 1;
        int baseDigit = devanagari ? DevanagariZero : AsciiZero;
        while (p >= start)
        {
            destination[p--] = (char)(baseDigit + (v % 10));
            v /= 10;
        }
        charsWritten = start + digits;
        return true;
    }

    /// <summary>
    /// Parses a number from <paramref name="source"/>, accepting either ASCII or Devanagari digits.
    /// A leading minus sign is honoured. Zero allocation.
    /// </summary>
    public static bool TryParse(ReadOnlySpan<char> source, out long value)
    {
        value = 0;
        if (source.IsEmpty) return false;

        int i = 0;
        bool neg = false;
        if (source[0] == '-') { neg = true; i = 1; }
        if (i >= source.Length) return false;

        long acc = 0;
        for (; i < source.Length; i++)
        {
            char c = source[i];
            int digit;
            if ((uint)(c - '0') <= 9u) digit = c - '0';
            else if ((uint)(c - '\u0966') <= 9u) digit = c - '\u0966';
            else return false;
            acc = acc * 10 + digit;
        }

        value = neg ? -acc : acc;
        return true;
    }
}