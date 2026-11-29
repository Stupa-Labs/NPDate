using System;

namespace StupaLabs.Utility.NPDate.Calendar;

/// <summary>Precalculated month-opening days for the BS 2000–2099 calendar range.</summary>
internal static class PrecalculatedMonthStarts
{
    internal const int MinYear = 2000;
    internal const int MaxYear = 2099;

    internal static bool Covers(int bsYear) => bsYear >= MinYear && bsYear <= MaxYear;

    internal static int GetMonthStartAdDayNumber(int bsYear, int bsMonth)
    {
        if (!Covers(bsYear)) throw new ArgumentOutOfRangeException(nameof(bsYear));
        if ((uint)(bsMonth - 1) >= 12u) throw new ArgumentOutOfRangeException(nameof(bsMonth));
        return GeneratedTable.Data[(bsYear - MinYear) * 12 + bsMonth - 1];
    }

    internal static int GetNextYearStartAdDayNumber(int bsYear)
    {
        if (!Covers(bsYear)) throw new ArgumentOutOfRangeException(nameof(bsYear));
        return GeneratedTable.Data[(bsYear - MinYear + 1) * 12];
    }
}
