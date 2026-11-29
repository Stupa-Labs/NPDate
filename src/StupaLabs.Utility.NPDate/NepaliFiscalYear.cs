using System;
using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate;

/// <summary>A Nepal fiscal year from Shrawan 1 through the final day of Ashadh.</summary>
public readonly struct NepaliFiscalYear : IEquatable<NepaliFiscalYear>, IComparable<NepaliFiscalYear>
{
    /// <summary>Creates the fiscal year beginning in the supplied BS year.</summary>
    public NepaliFiscalYear(int year) => Year = year;

    /// <summary>BS year in which this fiscal year begins.</summary>
    public int Year { get; }

    /// <summary>Shrawan 1 of this fiscal year.</summary>
    public NepaliDateTime Start => new(Year, 4, 1);

    /// <summary>The final day of Ashadh in the following BS year.</summary>
    public NepaliDateTime End
    {
        get
        {
            int year = checked(Year + 1);
            return new NepaliDateTime(year, 3, BsLookupTable.GetMonthLength(year, 3));
        }
    }

    /// <summary>Returns whether <paramref name="date"/> belongs to this fiscal year.</summary>
    public bool Contains(NepaliDateTime date) => date >= Start && date <= End;

    /// <inheritdoc />
    public bool Equals(NepaliFiscalYear other) => Year == other.Year;
    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is NepaliFiscalYear other && Equals(other);
    /// <inheritdoc />
    public override int GetHashCode() => Year;
    /// <inheritdoc />
    public int CompareTo(NepaliFiscalYear other) => Year.CompareTo(other.Year);
    /// <inheritdoc />
    public override string ToString() => $"FY {Year}/{(Year + 1) % 100:D2}";

    /// <summary>Returns the start of the specified fiscal year.</summary>
    public static NepaliDateTime FiscalYearStart(int fiscalYear) => new(fiscalYear, 4, 1);
    /// <summary>Returns the final day of Ashadh in the specified fiscal year.</summary>
    public static NepaliDateTime FiscalYearEnd(int fiscalYear) => new NepaliFiscalYear(fiscalYear).End;
    /// <summary>Gets the starting BS year of the fiscal year containing the date.</summary>
    public static int GetFiscalYearNumber(NepaliDateTime date) => date.Month >= 4 ? date.Year : date.Year - 1;
    /// <summary>Gets the starting BS year of the fiscal year containing the date.</summary>
    public static int GetFiscalYear(NepaliDateTime date) => GetFiscalYearNumber(date);
    /// <summary>Gets whether the date is Shrawan 1.</summary>
    public static bool IsFiscalYearStart(NepaliDateTime date) => date.Month == 4 && date.Day == 1;
    /// <summary>Gets the first day of the specified fiscal quarter.</summary>
    public static NepaliDateTime FiscalQuarterStart(int fiscalYear, int quarter)
    {
        if ((uint)(quarter - 1) >= 4u) throw new ArgumentOutOfRangeException(nameof(quarter));
        return quarter == 4
            ? new NepaliDateTime(checked(fiscalYear + 1), 1, 1)
            : new NepaliDateTime(fiscalYear, 4 + (quarter - 1) * 3, 1);
    }
    /// <summary>Gets the final day of the specified fiscal quarter.</summary>
    public static NepaliDateTime FiscalQuarterEnd(int fiscalYear, int quarter)
    {
        var start = FiscalQuarterStart(fiscalYear, quarter);
        var finalMonth = start.AddMonths(2);
        return new NepaliDateTime(finalMonth.Year, finalMonth.Month,
            BsLookupTable.GetMonthLength(finalMonth.Year, finalMonth.Month));
    }
    /// <summary>Gets the final day of Ashadh in the fiscal year containing the date.</summary>
    public static NepaliDateTime LastDayOfAshadh(NepaliDateTime date)
        => FiscalYearEnd(GetFiscalYearNumber(date));

    /// <summary>Equality operator.</summary>
    public static bool operator ==(NepaliFiscalYear left, NepaliFiscalYear right) => left.Equals(right);
    /// <summary>Inequality operator.</summary>
    public static bool operator !=(NepaliFiscalYear left, NepaliFiscalYear right) => !left.Equals(right);
    /// <summary>Less-than operator.</summary>
    public static bool operator <(NepaliFiscalYear left, NepaliFiscalYear right) => left.CompareTo(right) < 0;
    /// <summary>Greater-than operator.</summary>
    public static bool operator >(NepaliFiscalYear left, NepaliFiscalYear right) => left.CompareTo(right) > 0;
    /// <summary>Less-than-or-equal operator.</summary>
    public static bool operator <=(NepaliFiscalYear left, NepaliFiscalYear right) => left.CompareTo(right) <= 0;
    /// <summary>Greater-than-or-equal operator.</summary>
    public static bool operator >=(NepaliFiscalYear left, NepaliFiscalYear right) => left.CompareTo(right) >= 0;
}
