using System;

namespace StupaLabs.Utility.NPDate.Calendar;

/// <summary>Precalculated month-opening days for the BS 2000–2099 calendar range.</summary>
internal static partial class PrecalculatedMonthStarts
{
    internal const int MinYear = 2000;
    internal const int MaxYear = 2099;

    private static readonly int[] Data = LoadData();

    internal static bool Covers(int bsYear) => bsYear >= MinYear && bsYear <= MaxYear;

    internal static int GetMonthStartAdDayNumber(int bsYear, int bsMonth)
    {
        if (!Covers(bsYear)) throw new ArgumentOutOfRangeException(nameof(bsYear));
        if ((uint)(bsMonth - 1) >= 12u) throw new ArgumentOutOfRangeException(nameof(bsMonth));
        return Data[(bsYear - MinYear) * 12 + bsMonth - 1];
    }

    internal static int GetNextYearStartAdDayNumber(int bsYear)
    {
        if (!Covers(bsYear)) throw new ArgumentOutOfRangeException(nameof(bsYear));
        return Data[(bsYear - MinYear + 1) * 12];
    }
}
