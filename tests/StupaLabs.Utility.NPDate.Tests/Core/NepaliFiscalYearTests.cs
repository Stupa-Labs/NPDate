using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate.Tests.Core;

[Trait("Category", "FiscalYear")]
public sealed class NepaliFiscalYearTests
{
    [Theory]
    [InlineData(2083)]
    [InlineData(2084)]
    [InlineData(2085)]
    [InlineData(2086)]
    [InlineData(2087)]
    public void FiscalYearStart_IsShrawanOne(int fiscalYear)
        => Assert.Equal(new NepaliDateTime(fiscalYear, 4, 1), NepaliFiscalYear.FiscalYearStart(fiscalYear));

    [Theory]
    [InlineData(2080)]
    [InlineData(2081)]
    [InlineData(2082)]
    [InlineData(2083)]
    [InlineData(2087)]
    public void FiscalYearEnd_IsLastDayOfAshadhInFollowingYear(int fiscalYear)
    {
        int endingYear = fiscalYear + 1;
        var expected = new NepaliDateTime(endingYear, 3, BsLookupTable.GetMonthLength(endingYear, 3));
        Assert.Equal(expected, NepaliFiscalYear.FiscalYearEnd(fiscalYear));
    }

    [Theory]
    [InlineData(2083, 4, 1, 2083)]
    [InlineData(2083, 4, 2, 2083)]
    [InlineData(2083, 12, 30, 2083)]
    [InlineData(2084, 1, 1, 2083)]
    [InlineData(2084, 3, 1, 2083)]
    [InlineData(2084, 3, 31, 2083)]
    [InlineData(2084, 4, 1, 2084)]
    public void GetFiscalYear_ReturnsContainingFiscalYear(int year, int month, int day, int expected)
        => Assert.Equal(expected, NepaliFiscalYear.GetFiscalYear(new NepaliDateTime(year, month, day)));

    [Theory]
    [InlineData(2083, 4, 1, true)]
    [InlineData(2083, 4, 2, false)]
    [InlineData(2083, 3, 1, false)]
    [InlineData(2084, 4, 1, true)]
    public void IsFiscalYearStart_MatchesShrawanOne(int year, int month, int day, bool expected)
        => Assert.Equal(expected, NepaliFiscalYear.IsFiscalYearStart(new NepaliDateTime(year, month, day)));

    [Theory]
    [InlineData(2083)]
    [InlineData(2084)]
    [InlineData(2087)]
    [InlineData(2088)]
    public void IsFiscalYearEnd_MatchesLastAshadhDay(int year)
    {
        int lastDay = BsLookupTable.GetMonthLength(year, 3);
        Assert.True(NepaliFiscalYear.IsFiscalYearEnd(new NepaliDateTime(year, 3, lastDay)));
        Assert.False(NepaliFiscalYear.IsFiscalYearEnd(new NepaliDateTime(year, 3, lastDay - 1)));
        Assert.False(NepaliFiscalYear.IsFiscalYearEnd(new NepaliDateTime(year, 2, 1)));
    }

    [Theory]
    [InlineData(2083, 4, 1, 1)]
    [InlineData(2083, 6, 30, 1)]
    [InlineData(2083, 7, 1, 2)]
    [InlineData(2083, 9, 30, 2)]
    [InlineData(2083, 10, 1, 3)]
    [InlineData(2083, 12, 30, 3)]
    [InlineData(2084, 1, 1, 4)]
    [InlineData(2084, 3, 31, 4)]
    public void GetFiscalQuarter_ReturnsQuarterContainingDate(int year, int month, int day, int expected)
        => Assert.Equal(expected, NepaliFiscalYear.GetFiscalQuarter(new NepaliDateTime(year, month, day)));

    [Theory]
    [InlineData(1, 2083, 4, 1)]
    [InlineData(2, 2083, 7, 1)]
    [InlineData(3, 2083, 10, 1)]
    [InlineData(4, 2084, 1, 1)]
    [InlineData(1, 2087, 4, 1)]
    [InlineData(4, 2088, 1, 1)]
    public void FiscalQuarterStart_IsFirstDayOfQuarter(int quarter, int expectedYear, int expectedMonth, int expectedDay)
        => Assert.Equal(new NepaliDateTime(expectedYear, expectedMonth, expectedDay),
            NepaliFiscalYear.FiscalQuarterStart(quarter == 4 ? expectedYear - 1 : expectedYear, quarter));

    [Theory]
    [InlineData(2083, 1)]
    [InlineData(2083, 2)]
    [InlineData(2083, 3)]
    [InlineData(2083, 4)]
    [InlineData(2087, 1)]
    [InlineData(2087, 4)]
    public void FiscalQuarterEnd_IsDayBeforeNextQuarter(int fiscalYear, int quarter)
    {
        var expected = NepaliFiscalYear.FiscalQuarterStart(fiscalYear, quarter).AddMonths(3).AddDays(-1);
        Assert.Equal(expected, NepaliFiscalYear.FiscalQuarterEnd(fiscalYear, quarter));
    }

    [Theory]
    [InlineData(2083, 4, 1)]
    [InlineData(2083, 10, 10)]
    [InlineData(2084, 3, 31)]
    [InlineData(2087, 4, 1)]
    public void LastDayOfAshadh_ReturnsSameFiscalYearEnd(int year, int month, int day)
    {
        var date = new NepaliDateTime(year, month, day);
        Assert.Equal(NepaliFiscalYear.FiscalYearEnd(NepaliFiscalYear.GetFiscalYear(date)),
            NepaliFiscalYear.LastDayOfAshadh(date));
    }

    [Theory]
    [InlineData(2080)]
    [InlineData(2081)]
    [InlineData(2082)]
    [InlineData(2083)]
    [InlineData(2084)]
    public void FiscalYearStartEnd_AreInclusiveAndConsecutive(int fiscalYear)
    {
        var start = NepaliFiscalYear.FiscalYearStart(fiscalYear);
        var end = NepaliFiscalYear.FiscalYearEnd(fiscalYear);
        Assert.Equal(fiscalYear, NepaliFiscalYear.GetFiscalYear(start));
        Assert.Equal(fiscalYear, NepaliFiscalYear.GetFiscalYear(end));
        Assert.Equal(NepaliFiscalYear.FiscalYearStart(fiscalYear + 1), end.AddDays(1).GetFiscalYearStart());
        Assert.Equal(end, start.GetFiscalYearEnd());
    }

    [Theory]
    [InlineData(2083)]
    [InlineData(2084)]
    [InlineData(2085)]
    [InlineData(2086)]
    public void QuarterBoundaries_AreContinuous(int fiscalYear)
    {
        for (int quarter = 1; quarter <= 4; quarter++)
        {
            var start = NepaliFiscalYear.FiscalQuarterStart(fiscalYear, quarter);
            var end = NepaliFiscalYear.FiscalQuarterEnd(fiscalYear, quarter);
            Assert.Equal(start.AddMonths(3).AddDays(-1), end);
            if (quarter < 4)
                Assert.Equal(end.AddDays(1), NepaliFiscalYear.FiscalQuarterStart(fiscalYear, quarter + 1));
        }
        Assert.Equal(NepaliFiscalYear.FiscalYearStart(fiscalYear + 1),
            NepaliFiscalYear.FiscalQuarterEnd(fiscalYear, 4).AddDays(1));
    }

    [Theory]
    [InlineData(368)]
    [InlineData(3069)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void FiscalYearStart_RejectsOutOfRangeYear(int fiscalYear)
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliFiscalYear.FiscalYearStart(fiscalYear));

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void FiscalQuarterStart_RejectsInvalidQuarter(int quarter)
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliFiscalYear.FiscalQuarterStart(2083, quarter));

    [Fact]
    public void FiscalYearLookup_RejectsDatesWithoutSupportedContainingFiscalYear()
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliFiscalYear.GetFiscalYear(NepaliDateTime.MinValue));

    [Fact]
    public void FiscalQuarterEnd_RejectsOutOfRangeFiscalYear()
        => Assert.Throws<ArgumentOutOfRangeException>(() => NepaliFiscalYear.FiscalQuarterEnd(3069, 1));

    [Fact]
    public void DateInstanceFiscalHelpers_DelegateToNepaliFiscalYear()
    {
        var date = new NepaliDateTime(2084, 2, 10);
        Assert.Equal(NepaliFiscalYear.FiscalYearStart(2083), date.GetFiscalYearStart());
        Assert.Equal(NepaliFiscalYear.FiscalYearEnd(2083), date.GetFiscalYearEnd());
        Assert.False(date.IsFiscalYearStart());
        Assert.False(date.IsFiscalYearEnd());
        Assert.Equal(4, date.GetFiscalQuarter());
    }

    [Fact]
    public void AnomalyYear_2087FiscalOperationsRemainValid()
    {
        var end = NepaliFiscalYear.FiscalYearEnd(2087);
        Assert.Equal(2087, NepaliFiscalYear.GetFiscalYear(end));
        Assert.Equal(2088, end.Year);
        Assert.Equal(BsLookupTable.GetMonthLength(2088, 3), end.Day);
    }

    [Fact]
    public void EveryDay_MapsToOneFiscalYearAndQuarter()
    {
        for (int year = 2080; year <= 2090; year++)
        for (int month = 1; month <= 12; month++)
        for (int day = 1; day <= BsLookupTable.GetMonthLength(year, month); day++)
        {
            var date = new NepaliDateTime(year, month, day);
            int fiscalYear = NepaliFiscalYear.GetFiscalYear(date);
            Assert.InRange(fiscalYear, year - 1, year);
            Assert.InRange(NepaliFiscalYear.GetFiscalQuarter(date), 1, 4);
            Assert.True(date >= NepaliFiscalYear.FiscalYearStart(fiscalYear)
                && date <= NepaliFiscalYear.FiscalYearEnd(fiscalYear));
        }
    }
}
