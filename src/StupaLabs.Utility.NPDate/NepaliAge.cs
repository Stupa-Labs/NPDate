using System.Runtime.CompilerServices;

namespace StupaLabs.Utility.NPDate;

/// <summary>
/// Elapsed age expressed as whole Bikram Sambat years, months, and days.
/// </summary>
/// <remarks>
/// The breakdown counts the largest whole years, then months, then days that fit
/// between the supplied values. Calendar month lengths are used when borrowing days.
/// </remarks>
public readonly struct NepaliAge : IEquatable<NepaliAge>
{
    /// <summary>Gets the whole elapsed years.</summary>
    public int Years { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; }

    /// <summary>Gets the remaining whole months, from 0 through 11.</summary>
    public int Months { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; }

    /// <summary>Gets the remaining whole days.</summary>
    public int Days { [MethodImpl(MethodImplOptions.AggressiveInlining)] get; }

    /// <summary>Creates a non-negative age breakdown.</summary>
    /// <param name="years">Whole years.</param>
    /// <param name="months">Remaining months, from 0 through 11.</param>
    /// <param name="days">Remaining days.</param>
    /// <exception cref="ArgumentOutOfRangeException">A component is negative or months exceeds 11.</exception>
    public NepaliAge(int years, int months, int days)
    {
        if (years < 0) throw new ArgumentOutOfRangeException(nameof(years));
        if ((uint)months > 11) throw new ArgumentOutOfRangeException(nameof(months));
        if (days < 0) throw new ArgumentOutOfRangeException(nameof(days));

        Years = years;
        Months = months;
        Days = days;
    }

    /// <summary>Calculates the elapsed civil age from <paramref name="from"/> through <paramref name="to"/>.</summary>
    /// <param name="from">The starting BS date-time.</param>
    /// <param name="to">The ending BS date-time.</param>
    /// <returns>The elapsed years, months, and days.</returns>
    /// <exception cref="ArgumentException"><paramref name="to"/> is earlier than <paramref name="from"/>.</exception>
    public static NepaliAge Between(NepaliDateTime from, NepaliDateTime to)
    {
        if (to < from)
            throw new ArgumentException("The ending date-time must be on or after the starting date-time.", nameof(to));

        int years = to.Year - from.Year;
        int months = to.Month - from.Month;
        int days = to.Day - from.Day;

        if (days == 0 && to.TimeOfDay < from.TimeOfDay)
            days = -1;

        if (days < 0)
        {
            months--;
            int previousMonth = to.Month - 1;
            int previousYear = to.Year;
            if (previousMonth < 1)
            {
                previousMonth = 12;
                previousYear--;
            }

            days += NepaliDateTime.GetMonthLength(previousYear, previousMonth);
        }

        if (months < 0)
        {
            years--;
            months += 12;
        }

        return new NepaliAge(years, months, days);
    }

    /// <inheritdoc />
    public bool Equals(NepaliAge other)
        => Years == other.Years && Months == other.Months && Days == other.Days;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is NepaliAge other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(Years, Months, Days);

    /// <inheritdoc />
    public override string ToString() => $"{Years}y {Months}m {Days}d";

    /// <summary>Determines whether two age values are equal.</summary>
    public static bool operator ==(NepaliAge left, NepaliAge right) => left.Equals(right);

    /// <summary>Determines whether two age values are not equal.</summary>
    public static bool operator !=(NepaliAge left, NepaliAge right) => !left.Equals(right);
}
