using System;
using StupaLabs.Utility.NPDate.Astronomy;

namespace StupaLabs.Utility.NPDate.Calendar;

/// <summary>Builds BS month boundaries from astronomical Sankranti calculations.</summary>
/// <remarks>
/// The astronomical builder is under investigation for the time-varying solar residual tracked as C-5.
/// For BS 2000–2099, the runtime lookup uses month boundaries validated against NepDate v2.0.7.
/// Results outside that range are best-effort until the astronomy is independently validated.
/// </remarks>
[System.Diagnostics.CodeAnalysis.Experimental("NPDATE_C5")]
public static class BsMonthBuilder
{
    public const int MinBsYear = 369;
    public const int MaxBsYear = 3069;

    public static int[] ComputeMonthLengths(int bsYear)
    {
        var starts = ComputeMonthStarts(bsYear);
        var lengths = new int[12];
        for (int m = 0; m < 12; m++)
            lengths[m] = starts[m + 1].DayNumber - starts[m].DayNumber;
        return lengths;
    }

    /// <summary>
    /// Returns the AD date (Nepal civil) of the first day of each BS month,
    /// plus next year's Baishakh 1 (element 12). The sunset rule is applied:
    /// if the Sankranti falls after sunset NPT, the month starts the next day.
    /// </summary>
    public static DateOnly[] ComputeMonthStarts(int bsYear)
    {
        ValidateYear(bsYear);

        var starts = new DateOnly[13];
        if (PrecalculatedMonthStarts.Covers(bsYear))
        {
            for (int month = 0; month < 12; month++)
                starts[month] = DateOnly.FromDayNumber(
                    PrecalculatedMonthStarts.GetMonthStartAdDayNumber(bsYear, month + 1));
            starts[12] = DateOnly.FromDayNumber(
                PrecalculatedMonthStarts.GetNextYearStartAdDayNumber(bsYear));
            return starts;
        }

        for (int sign = 0; sign < 12; sign++)
        {
            var jd = SankrantiCalculator.FindSankranti(sign, bsYear);
            starts[sign] = SankrantiToMonthStart(jd);
        }
        starts[12] = SankrantiToMonthStart(
            SankrantiCalculator.FindSankranti(0, bsYear + 1));

        return starts;
    }

    public static int GetMonthLength(int bsYear, int bsMonth)
    {
        if (bsMonth < 1 || bsMonth > 12)
            throw new ArgumentOutOfRangeException(nameof(bsMonth), "BS month must be 1–12.");
        return ComputeMonthLengths(bsYear)[bsMonth - 1];
    }

    public static DateOnly GetMonthStart(int bsYear, int bsMonth)
    {
        if (bsMonth < 1 || bsMonth > 12)
            throw new ArgumentOutOfRangeException(nameof(bsMonth), "BS month must be 1–12.");
        return ComputeMonthStarts(bsYear)[bsMonth - 1];
    }

    public static DateOnly GetYearStart(int bsYear) => GetMonthStart(bsYear, 1);

    public static int GetYearLength(int bsYear)
    {
        ValidateYear(bsYear);
        var starts = ComputeMonthStarts(bsYear);
        int total = starts[12].DayNumber - starts[0].DayNumber;
        if (total < 355 || total > 375)
            throw new InvalidOperationException(
                $"BS {bsYear} computed {total} days — outside [355, 375]. " +
                "This indicates a data error, not a calendar anomaly. " +
                "Check the astronomical builder and precalculated table.");
        return total;
    }

    // ─────────────────────────────────────────────────────────────
    //  Day-assignment rule (Nepal Panchanga Nirnayak Samiti convention)
    // ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Returns the Nepal civil date that opens the BS month whose Sankranti is at
    /// <paramref name="sankrantiJd"/> (UT). If the Sankranti occurs after sunset NPT
    /// on its civil date, the month begins the next day.
    /// </summary>
    private static DateOnly SankrantiToMonthStart(JulianDay sankrantiJd)
    {
        var civilDate = NepalTime.ToNepalDate(sankrantiJd);
        var sankrantiTimeNpt = NepalTime.ToNepalDateTime(sankrantiJd).TimeOfDay;

        // Evaluate sunset on the UT day that contains civilDate.
        // Use UT noon of civilDate — unambiguous, inside that UT day.
        var civilUtNoon = new JulianDay(JulianDay.FromDateOnly(civilDate).Value + 0.5);
        var sunsetJd = SunriseCalculator.Sunset(civilUtNoon);
        var sunsetTimeNpt = NepalTime.ToNepalDateTime(sunsetJd).TimeOfDay;

        return sankrantiTimeNpt > sunsetTimeNpt
            ? civilDate.AddDays(1)
            : civilDate;
    }

    private static void ValidateYear(int bsYear)
    {
        if (bsYear < MinBsYear || bsYear > MaxBsYear)
            throw new ArgumentOutOfRangeException(nameof(bsYear),
                $"BS year must be between {MinBsYear} and {MaxBsYear} (inclusive).");
    }
}
