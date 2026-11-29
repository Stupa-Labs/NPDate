namespace StupaLabs.Utility.NPDate;

/// <summary>Convenience fiscal-year predicates and boundary accessors for BS dates.</summary>
public static class NepaliDateTimeExtensions
{
    /// <summary>Converts a Gregorian date to the corresponding BS date.</summary>
    public static NepaliDateTime ToNPDate(this DateOnly ad) => NepaliDateTime.FromAdDate(ad);

    /// <summary>Converts a Gregorian wall-clock value to the corresponding BS date and time.</summary>
    public static NepaliDateTime ToNPDate(this DateTime ad) => NepaliDateTime.FromDateTime(ad);

    /// <summary>Converts a Gregorian date to the corresponding BS date.</summary>
    public static NepaliDateTime ToBS(this DateOnly ad) => NepaliDateTime.FromAdDate(ad);

    /// <summary>Converts a Gregorian wall-clock value to the corresponding BS date and time.</summary>
    public static NepaliDateTime ToBS(this DateTime ad) => NepaliDateTime.FromDateTime(ad);

    /// <summary>Converts this BS value to a Gregorian date.</summary>
    public static DateOnly ToADDate(this NepaliDateTime bs) => bs.ToAdDate();

    /// <summary>Converts this BS value to a Gregorian wall-clock value.</summary>
    public static DateTime ToADDateTime(this NepaliDateTime bs) => bs.ToDateTime();

    /// <summary>Gets the fiscal year containing this BS date.</summary>
    public static NepaliFiscalYear GetFiscalYear(this NepaliDateTime bs)
        => new(NepaliFiscalYear.GetFiscalYearNumber(bs));

    /// <summary>Gets the start of the fiscal year containing this date.</summary>
    public static NepaliDateTime GetFiscalYearStart(this NepaliDateTime date)
        => NepaliFiscalYear.FiscalYearStart(NepaliFiscalYear.GetFiscalYearNumber(date));

    /// <summary>Gets the end of the fiscal year containing this date.</summary>
    public static NepaliDateTime GetFiscalYearEnd(this NepaliDateTime date)
        => NepaliFiscalYear.FiscalYearEnd(NepaliFiscalYear.GetFiscalYearNumber(date));

    /// <summary>Returns true when this date is Shrawan 1.</summary>
    public static bool IsFiscalYearStart(this NepaliDateTime date)
        => NepaliFiscalYear.IsFiscalYearStart(date);

    /// <summary>Returns true when this date is the final day of Ashadh.</summary>
    public static bool IsFiscalYearEnd(this NepaliDateTime date)
        => date.Month == 3 && date.Day == Calendar.BsLookupTable.GetMonthLength(date.Year, 3);

    /// <summary>Returns true when this date is the last day of Ashadh.</summary>
    public static bool IsLastDayOfAshadh(this NepaliDateTime date)
        => IsFiscalYearEnd(date);
}
