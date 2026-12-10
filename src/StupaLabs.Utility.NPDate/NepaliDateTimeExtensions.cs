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
    /// <summary>Gets the fiscal-year starting BS year containing this date.</summary>
    public static int GetFiscalYear(this NepaliDateTime bs)
        => NepaliFiscalYear.GetFiscalYear(bs);
}
