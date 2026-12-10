using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

public sealed class BsMonthBuilderTests
{
    [Fact]
    public void ModernMonthStarts_AreStrictlyIncreasing()
    {
        for (int year = 2000; year <= 2099; year++)
        {
            var starts = BsMonthBuilder.ComputeMonthStarts(year);
            for (int month = 1; month < starts.Length; month++)
                Assert.True(starts[month].DayNumber > starts[month - 1].DayNumber,
                    $"BS {year}: month boundary {month} is not increasing.");
        }
    }

    [Fact]
    public void ModernMonthLengths_AreWithinCalendarRange()
    {
        for (int year = 2000; year <= 2099; year++)
        {
            var lengths = BsMonthBuilder.ComputeMonthLengths(year);
            for (int month = 0; month < lengths.Length; month++)
                Assert.InRange(lengths[month], 29, 32);
        }
    }

    [Fact]
    public void ModernYearLengths_MatchOracleBoundaries()
    {
        for (int year = 2000; year <= 2099; year++)
        {
            var starts = BsMonthBuilder.ComputeMonthStarts(year);
            int days = starts[12].DayNumber - starts[0].DayNumber;

            if (year == 2087)
            {
                Assert.Equal(367, days); // NepDate 2.0.7 oracle boundaries.
                Assert.Throws<InvalidOperationException>(() => BsMonthBuilder.GetYearLength(year));
            }
            else if (year == 2090)
            {
                Assert.Equal(364, days); // NepDate 2.0.7 oracle boundaries.
                Assert.Throws<InvalidOperationException>(() => BsMonthBuilder.GetYearLength(year));
            }
            else
            {
                Assert.True(days is 365 or 366, $"BS {year} has {days} days.");
                Assert.Equal(days, BsMonthBuilder.GetYearLength(year));
            }
        }
    }

    [Fact]
    public void SampledAstronomyYearLengths_Are365Or366Days()
    {
        int[] years = { 1900, 1950, 2100, 2500, 3000 };
        foreach (int year in years)
        {
            int days = BsMonthBuilder.GetYearLength(year);
            Assert.True(days is 365 or 366, $"BS {year} has {days} days.");
        }
    }

    [Theory]
    [InlineData(368)]
    [InlineData(3070)]
    public void InvalidYear_Throws(int bsYear)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BsMonthBuilder.ComputeMonthLengths(bsYear));

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void InvalidMonth_Throws(int bsMonth)
        => Assert.Throws<ArgumentOutOfRangeException>(() => BsMonthBuilder.GetMonthLength(2082, bsMonth));
}
