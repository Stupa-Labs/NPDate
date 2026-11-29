using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate.Tests.Core;

public class NepaliFiscalYearTests
{
    [Fact]
    public void FiscalYear_2083_Start_MatchesShrawanOne()
        => Assert.Equal(new NepaliDateTime(2083, 4, 1), new NepaliFiscalYear(2083).Start);

    [Theory]
    [InlineData(2079)]
    [InlineData(2080)]
    [InlineData(2081)]
    [InlineData(2082)]
    [InlineData(2083)]
    public void FiscalYear_StartEndAndContainment_Agree(int fiscalYear)
    {
        var fy = new NepaliFiscalYear(fiscalYear);
        var start = fy.Start;
        var end = fy.End;
        Assert.Equal(4, start.Month);
        Assert.Equal(1, start.Day);
        Assert.Equal(fiscalYear, start.GetFiscalYear().Year);
        Assert.Equal(fiscalYear, end.GetFiscalYear().Year);
        Assert.True(fy.Contains(start));
        Assert.True(fy.Contains(end));
        Assert.Equal(BsLookupTable.GetMonthLength(fiscalYear + 1, 3), end.Day);
        Assert.True(start.IsFiscalYearStart());
        Assert.True(end.IsFiscalYearEnd());
        Assert.Equal(start, end.GetFiscalYearStart());
        Assert.Equal(end, start.GetFiscalYearEnd());
    }

    [Theory]
    [InlineData(1, 4)]
    [InlineData(2, 7)]
    [InlineData(3, 10)]
    [InlineData(4, 1)]
    public void FiscalQuarterStart_UsesExpectedMonth(int quarter, int expectedMonth)
    {
        var start = NepaliFiscalYear.FiscalQuarterStart(2083, quarter);
        Assert.Equal(expectedMonth, start.Month);
        Assert.Equal(quarter == 4 ? 2084 : 2083, start.Year);
        Assert.Equal(1, start.Day);
    }

    [Fact]
    public void FiscalQuarterBoundaries_AreConsecutive()
    {
        for (int quarter = 1; quarter <= 4; quarter++)
        {
            var start = NepaliFiscalYear.FiscalQuarterStart(2083, quarter);
            var end = NepaliFiscalYear.FiscalQuarterEnd(2083, quarter);
            Assert.Equal(quarter == 4 ? 3 : start.Month + 2, end.Month);
            Assert.True(end > start);
            if (quarter < 4) Assert.Equal(end.AddDays(1), NepaliFiscalYear.FiscalQuarterStart(2083, quarter + 1));
        }
    }

    [Theory]
    [InlineData(2082, 4, 1, 2082)]
    [InlineData(2082, 12, 30, 2082)]
    [InlineData(2083, 1, 1, 2082)]
    [InlineData(2083, 3, 30, 2082)]
    [InlineData(2083, 4, 1, 2083)]
    public void GetFiscalYear_MatchesExpected(int y, int m, int d, int expected)
        => Assert.Equal(expected, new NepaliDateTime(y, m, d).GetFiscalYear().Year);

    [Fact]
    public void FiscalYear_ToString_UsesNepalLabel()
        => Assert.Equal("FY 2082/83", new NepaliFiscalYear(2082).ToString());

    [Fact]
    public void Extensions_ConvertAndClassifyDates()
    {
        var ad = new DateOnly(2026, 11, 25);
        var bs = ad.ToNPDate();
        Assert.Equal(new NepaliDateTime(2083, 8, 9), bs);
        Assert.Equal(bs, ad.ToBS());
        Assert.Equal(ad, bs.ToADDate());
        Assert.Equal(new NepaliFiscalYear(2083), bs.GetFiscalYear());
        var adTime = new DateTime(2026, 11, 25, 14, 30, 0, DateTimeKind.Unspecified);
        var bsTime = adTime.ToNPDate();
        Assert.Equal(14, bsTime.Hour);
        Assert.Equal(adTime, bsTime.ToADDateTime());
    }
}
