using System;
using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate;

/// <summary>
/// Nepal fiscal-year helpers. A Nepali fiscal year runs from Shrawan 1 to the last day of
/// Ashadh of the following BS year and is identified by its starting BS year.
/// Q1 is BS months 4–6, Q2 months 7–9, Q3 months 10–12, and Q4 months 1–3 of the next BS year.
/// </summary>
public static class NepaliFiscalYear
{
    /// <summary>BS month number for Shrawan.</summary>
    public const int ShrawanMonth = 4;

    /// <summary>BS month number for Ashadh.</summary>
    public const int AshadhMonth = 3;

    /// <summary>Shrawan 1 of <paramref name="fiscalYear"/>.</summary>
    /// <param name="fiscalYear">The starting BS year of the fiscal year.</param>
    /// <returns>The first date in the fiscal year.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The fiscal year is outside the supported range.</exception>
    public static NepaliDateTime FiscalYearStart(int fiscalYear)
    {
        ValidateFiscalYear(fiscalYear);
        return new NepaliDateTime(fiscalYear, ShrawanMonth, 1);
    }

    /// <summary>Last day of Ashadh in <paramref name="fiscalYear"/>+1.</summary>
    /// <param name="fiscalYear">The starting BS year of the fiscal year.</param>
    /// <returns>The final date in the fiscal year.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The fiscal year is outside the supported range.</exception>
    public static NepaliDateTime FiscalYearEnd(int fiscalYear)
    {
        ValidateFiscalYear(fiscalYear);
        int endingYear = checked(fiscalYear + 1);
        return new NepaliDateTime(endingYear, AshadhMonth,
            BsLookupTable.GetMonthLength(endingYear, AshadhMonth));
    }

    /// <summary>Gets the fiscal year containing <paramref name="date"/>.</summary>
    /// <param name="date">The BS date to classify.</param>
    /// <returns>The fiscal year identified by its starting BS year.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The containing fiscal year is outside the supported range.</exception>
    public static int GetFiscalYear(NepaliDateTime date)
    {
        int fiscalYear = date.Month >= ShrawanMonth ? date.Year : date.Year - 1;
        ValidateFiscalYear(fiscalYear);
        return fiscalYear;
    }

    /// <summary>Returns whether <paramref name="date"/> is Shrawan 1.</summary>
    /// <param name="date">The BS date to check.</param>
    /// <returns><see langword="true"/> when the date begins a fiscal year.</returns>
    public static bool IsFiscalYearStart(NepaliDateTime date)
    {
        _ = GetFiscalYear(date);
        return date.Month == ShrawanMonth && date.Day == 1;
    }

    /// <summary>Returns whether <paramref name="date"/> is the last day of Ashadh.</summary>
    /// <param name="date">The BS date to check.</param>
    /// <returns><see langword="true"/> when the date ends a fiscal year.</returns>
    public static bool IsFiscalYearEnd(NepaliDateTime date)
    {
        _ = GetFiscalYear(date);
        return date.Month == AshadhMonth && date.Day == BsLookupTable.GetMonthLength(date.Year, AshadhMonth);
    }

    /// <summary>Gets the fiscal quarter containing <paramref name="date"/>.</summary>
    /// <param name="date">The BS date to classify.</param>
    /// <returns>The fiscal quarter number, from 1 through 4.</returns>
    public static int GetFiscalQuarter(NepaliDateTime date)
    {
        _ = GetFiscalYear(date);
        return date.Month switch
        {
            >= 4 and <= 6 => 1,
            >= 7 and <= 9 => 2,
            >= 10 and <= 12 => 3,
            _ => 4
        };
    }

    /// <summary>First day of the specified fiscal quarter.</summary>
    /// <param name="fiscalYear">The starting BS year of the fiscal year.</param>
    /// <param name="quarter">The quarter number, from 1 through 4.</param>
    /// <returns>The first date of the quarter.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The fiscal year or quarter is outside its supported range.</exception>
    public static NepaliDateTime FiscalQuarterStart(int fiscalYear, int quarter)
    {
        ValidateFiscalYear(fiscalYear);
        if ((uint)(quarter - 1) >= 4u) throw new ArgumentOutOfRangeException(nameof(quarter));
        return quarter switch
        {
            1 => new NepaliDateTime(fiscalYear, 4, 1),
            2 => new NepaliDateTime(fiscalYear, 7, 1),
            3 => new NepaliDateTime(fiscalYear, 10, 1),
            _ => new NepaliDateTime(checked(fiscalYear + 1), 1, 1)
        };
    }

    /// <summary>Last day of the specified fiscal quarter.</summary>
    /// <param name="fiscalYear">The starting BS year of the fiscal year.</param>
    /// <param name="quarter">The quarter number, from 1 through 4.</param>
    /// <returns>The final date of the quarter.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The fiscal year or quarter is outside its supported range.</exception>
    public static NepaliDateTime FiscalQuarterEnd(int fiscalYear, int quarter)
        => FiscalQuarterStart(fiscalYear, quarter).AddMonths(3).AddDays(-1);

    /// <summary>Last day of Ashadh for the fiscal year containing <paramref name="date"/>.</summary>
    /// <param name="date">A date in the fiscal year.</param>
    /// <returns>The final date of the containing fiscal year.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The containing fiscal year is outside the supported range.</exception>
    public static NepaliDateTime LastDayOfAshadh(NepaliDateTime date)
        => FiscalYearEnd(GetFiscalYear(date));

    private static void ValidateFiscalYear(int fiscalYear)
    {
        if (fiscalYear < BsLookupTable.MinBsYear || fiscalYear > BsLookupTable.MaxBsYear - 1)
            throw new ArgumentOutOfRangeException(nameof(fiscalYear),
                $"Fiscal year must be between {BsLookupTable.MinBsYear} and {BsLookupTable.MaxBsYear - 1}.");
    }
}
