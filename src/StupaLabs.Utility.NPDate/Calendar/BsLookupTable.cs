using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace StupaLabs.Utility.NPDate.Calendar;

/// <summary>
/// A precomputed direct-lookup table mapping every day in BS 369-01-01 to 3069-12-30
/// to its <c>(year, month, day)</c> components, in O(1) with zero allocations.
/// </summary>
/// <remarks>
/// <para>
/// Loaded once at type initialization from an embedded month-boundary table. After construction, <see cref="GetYearMonthDay"/> is a single
/// <see cref="uint"/> array read plus three bitwise operations — suitable for the
/// 2–3 ns target of the calendar's hot path.
/// </para>
/// <para>
/// <b>Pack layout</b> (21 of 32 bits used): <c>yearOffset:12 | month:4 | day:5</c>.
/// <c>yearOffset</c> = <c>bsYear − MinBsYear</c>, ≤ 2700 → fits in 12 bits.
/// </para>
/// </remarks>
public static class BsLookupTable
{
    public const int MinBsYear = 369;
    public const int MaxBsYear = 3069;
    public const int TotalBsYears = MaxBsYear - MinBsYear + 1;

    // ─────────────────────────────────────────────────────────────
    //  Table fields — populated in the static ctor
    // ─────────────────────────────────────────────────────────────
    private static readonly uint[] _dayToPackedYmd;
    private static readonly int[] _monthStartDayNumber;     // length = TotalBsYears * 12
    private static readonly int _tableStartAdDayNumber;
    private static readonly int _tableLengthDays;

    

    // ─────────────────────────────────────────────────────────────
    //  Public properties
    // ─────────────────────────────────────────────────────────────

    /// <summary>Total number of days in the table (BS 369-01-01 … 3069-12-30).</summary>
    public static int TotalDays => _tableLengthDays;

    /// <summary>AD day number of BS 369-01-01 (i.e. <c>DateOnly.DayNumber</c> of that Gregorian date).</summary>
    public static int TableStartAdDayNumber => _tableStartAdDayNumber;

    /// <summary>AD day number of the last day in the table (BS 3069-12-30).</summary>
    public static int TableEndAdDayNumber => _tableStartAdDayNumber + _tableLengthDays - 1;

    // ─────────────────────────────────────────────────────────────
    //  Hot path — O(1) component extraction
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Extracts <c>(year, month, day)</c> for the given BS day number
    /// (0 = BS 369-01-01).
    /// </summary>
    public static void GetYearMonthDay(int bsDayNumber,
                                    out int year, out int month, out int day)
    {
        if ((uint)bsDayNumber >= (uint)_tableLengthDays)
            throw new ArgumentOutOfRangeException(nameof(bsDayNumber),
                $"BS day number must be in [0, {_tableLengthDays}).");

        uint p = _dayToPackedYmd[bsDayNumber];
        year = MinBsYear + (int)(p >> 10);
        month = (int)((p >> 6) & 0xF);
        day = (int)(p & 0x3F);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetYear(int bsDayNumber)
    {
        if ((uint)bsDayNumber >= (uint)_tableLengthDays)
            throw new ArgumentOutOfRangeException(nameof(bsDayNumber));
        return MinBsYear + (int)(_dayToPackedYmd[bsDayNumber] >> 10);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetMonth(int bsDayNumber)
    {
        if ((uint)bsDayNumber >= (uint)_tableLengthDays)
            throw new ArgumentOutOfRangeException(nameof(bsDayNumber));
        return (int)((_dayToPackedYmd[bsDayNumber] >> 6) & 0xF);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetDay(int bsDayNumber)
    {
        if ((uint)bsDayNumber >= (uint)_tableLengthDays)
            throw new ArgumentOutOfRangeException(nameof(bsDayNumber));
        return (int)(_dayToPackedYmd[bsDayNumber] & 0x3F);
    }

    // ─────────────────────────────────────────────────────────────
    //  Reverse lookups
    // ─────────────────────────────────────────────────────────────

    /// <summary>BS day number of the first day of <paramref name="bsYear"/>-<paramref name="bsMonth"/>.</summary>
    public static int GetMonthStartDayNumber(int bsYear, int bsMonth)
    {
        ValidateYear(bsYear);
        if (bsMonth < 1 || bsMonth > 12)
            throw new ArgumentOutOfRangeException(nameof(bsMonth), "BS month must be 1–12.");
        return _monthStartDayNumber[(bsYear - MinBsYear) * 12 + (bsMonth - 1)];
    }
    /// <summary>Number of days in BS month <paramref name="bsMonth"/> (1–12) of <paramref name="bsYear"/>.</summary>
    public static int GetMonthLength(int bsYear, int bsMonth)
    {
        int start = GetMonthStartDayNumber(bsYear, bsMonth);
        int end;
        if (bsYear == MaxBsYear && bsMonth == 12)
            end = _tableLengthDays;
        else if (bsMonth == 12)
            end = GetMonthStartDayNumber(bsYear + 1, 1);
        else
            end = GetMonthStartDayNumber(bsYear, bsMonth + 1);
        return end - start;
    }

    /// <summary>BS day number of Baishakh 1 of <paramref name="bsYear"/>.</summary>
    public static int GetYearStartDayNumber(int bsYear)
        => GetMonthStartDayNumber(bsYear, 1);

    /// <summary>AD day number (as <see cref="DateOnly.DayNumber"/>) of the given BS day number.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToAdDayNumber(int bsDayNumber)
    {
        if ((uint)bsDayNumber >= (uint)_tableLengthDays)
            throw new ArgumentOutOfRangeException(nameof(bsDayNumber));
        return _tableStartAdDayNumber + bsDayNumber;
    }

    /// <summary>BS day number of the given AD day number (as <see cref="DateOnly.DayNumber"/>).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int FromAdDayNumber(int adDayNumber)
    {
        int bsDayNumber = adDayNumber - _tableStartAdDayNumber;
        if ((uint)bsDayNumber >= (uint)_tableLengthDays)
            throw new ArgumentOutOfRangeException(nameof(adDayNumber),
                $"AD day number is outside the supported range " +
                $"[{_tableStartAdDayNumber}, {_tableStartAdDayNumber + _tableLengthDays - 1}].");
        return bsDayNumber;
    }

    // ─────────────────────────────────────────────────────────────
    //  Build
    // ─────────────────────────────────────────────────────────────

    static BsLookupTable()
    {
        const int boundaryCount = TotalBsYears * 12 + 1;
        var boundaries = new int[boundaryCount];
        using (Stream stream = typeof(BsLookupTable).GetTypeInfo().Assembly
            .GetManifestResourceStream("StupaLabs.Utility.NPDate.Calendar.bs-month-starts.bin")
            ?? throw new InvalidOperationException("Embedded BS month-boundary table is missing."))
        using (var reader = new BinaryReader(stream))
        {
            for (int i = 0; i < boundaries.Length; i++) boundaries[i] = reader.ReadInt32();
            if (stream.Position != stream.Length)
                throw new InvalidDataException("Embedded BS month-boundary table has an unexpected length.");
        }

        int tableStartAdDayNumber = boundaries[0];
        int tableLengthDays = boundaries[^1] - tableStartAdDayNumber;
        var packed = new uint[tableLengthDays];
        var monthStarts = new int[TotalBsYears * 12];
        for (int yearOffset = 0; yearOffset < TotalBsYears; yearOffset++)
        {
            for (int monthOffset = 0; monthOffset < 12; monthOffset++)
            {
                int boundaryIndex = yearOffset * 12 + monthOffset;
                int start = boundaries[boundaryIndex] - tableStartAdDayNumber;
                int end = boundaries[boundaryIndex + 1] - tableStartAdDayNumber;
                monthStarts[boundaryIndex] = start;
                for (int dayOffset = 0; dayOffset < end - start; dayOffset++)
                    packed[start + dayOffset] = (uint)((yearOffset << 10) | ((monthOffset + 1) << 6) | (dayOffset + 1));
            }
        }

        _dayToPackedYmd = packed;
        _monthStartDayNumber = monthStarts;
        _tableLengthDays = tableLengthDays;
        _tableStartAdDayNumber = tableStartAdDayNumber;
    }

    // ─────────────────────────────────────────────────────────────
    //  Helpers
    // ─────────────────────────────────────────────────────────────

    private static void ValidateYear(int bsYear)
    {
        if (bsYear < MinBsYear || bsYear > MaxBsYear)
            throw new ArgumentOutOfRangeException(nameof(bsYear),
                $"BS year must be between {MinBsYear} and {MaxBsYear}.");
    }
}
