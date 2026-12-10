using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Astronomy;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests;

/// <summary>
/// Exercises the executable C# examples in README.md so they stay aligned with the public API.
/// </summary>
[Trait("Category", "Smoke")]
public class ReadmeSmokeTests
{
    [Fact]
    public void QuickStart_ConversionsAndFormatting()
    {
        NepaliDateTime today = new DateOnly(2026, 11, 25).ToNPDate();
        Assert.Equal(new DateOnly(2026, 11, 25), today.ToAdDate());
        Assert.Equal(2083, today.Year);
        Assert.Equal(8, today.Month);
        Assert.Equal(9, today.Day);

        var bs = new NepaliDateTime(2083, 8, 9);
        Assert.Equal("2083 Mangsir 09 Wednesday", bs.ToString("yyyy MMMM dd dddd"));
    }

    [Fact]
    public void CurrentTime_And_DateOnlySemantics()
    {
        Assert.Equal(0L, NepaliDateTime.Today.TimeOfDay.Ticks);
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}$", NepaliDateTime.Now.ToString());
        Assert.Matches(@"^\d{2}:\d{2}:\d{2}$", NepaliDateTime.Now.ToString("HH:mm:ss"));
        Assert.Matches(@"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$", NepaliDateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

        var now = NepaliDateTime.Now;
        Assert.Equal(now.ToAdDate(), NepaliDateTime.Today.ToAdDate());
        Assert.InRange(Math.Abs(now.TimeOfDay.Ticks - DateTime.UtcNow.AddHours(5.75).TimeOfDay.Ticks), 0, TimeSpan.TicksPerSecond * 3);
        Assert.InRange(Math.Abs(NepaliDateTime.UtcNow.TimeOfDay.Ticks - DateTime.UtcNow.TimeOfDay.Ticks), 0, TimeSpan.TicksPerSecond * 3);
        Assert.InRange(Math.Abs(NepaliDateTime.LocalNow.TimeOfDay.Ticks - DateTime.Now.TimeOfDay.Ticks), 0, TimeSpan.TicksPerSecond * 3);
    }

    [Fact]
    public void Formatting_EnglishAndNepali()
    {
        var bs = new NepaliDateTime(2083, 8, 9, 14, 35, 22);
        Assert.Equal("2083 Mangsir 09 Wednesday", bs.ToString("yyyy MMMM dd dddd"));
        Assert.Equal("२०८३ मंसिर ०९ बुधबार", bs.ToString("yyyy MMMM dd ddddN"));
        Assert.Equal("२०८३ मंसिर ०९", bs.ToNepaliString());
    }

    [Fact]
    public void Parsing_Examples()
    {
        Assert.Equal(new NepaliDateTime(2083, 8, 9), NepaliDateTime.Parse("2083-08-09"));
        Assert.Equal(new NepaliDateTime(2083, 8, 9, 14, 35, 22), NepaliDateTime.Parse("2083/08/09 14:35:22"));
        Assert.Equal(new NepaliDateTime(2083, 8, 9), NepaliDateTime.Parse("२०८३-०८-०९"));
        Assert.False(NepaliDateTime.TryParse("not a date", out _));
    }

    [Fact]
    public void FiscalYear_Examples()
    {
        var bs = new NepaliDateTime(2083, 8, 9);
        int fiscalYear = bs.GetFiscalYear();
        Assert.Equal(2083, fiscalYear);
        Assert.Equal(new NepaliDateTime(2083, 4, 1), NepaliFiscalYear.FiscalYearStart(fiscalYear));
        Assert.Equal(2084, bs.GetFiscalYearEnd().Year);
        Assert.Equal(3, bs.GetFiscalYearEnd().Month);
        Assert.Equal(new NepaliDateTime(2084, 4, 1), bs.GetFiscalYearEnd().AddDays(1));
        Assert.True(bs >= bs.GetFiscalYearStart() && bs <= bs.GetFiscalYearEnd());
    }

    [Fact]
    public void ConversionCheatSheet_Examples()
    {
        DateOnly dateOnly = new(2026, 11, 25);
        NepaliDateTime fromDateOnly = dateOnly.ToNPDate();
        DateTime dateTime = new(2026, 11, 25, 14, 35, 22);
        NepaliDateTime fromDateTime = dateTime.ToNPDate();
        DateOnly backToDateOnly = fromDateTime.ToAdDate();
        DateTime backToDateTime = fromDateTime.ToDateTime();

        Assert.Equal(dateOnly, fromDateOnly.ToAdDate());
        Assert.Equal(dateTime, backToDateTime);
        Assert.Equal(dateOnly, backToDateOnly);
        Assert.Equal(dateTime.TimeOfDay, fromDateTime.TimeOfDay);
    }

    [Fact]
    public void ComponentExamples()
    {
        var bs = new NepaliDateTime(2083, 8, 9, 14, 35, 22);
        Assert.Equal((2083, 8, 9, 14, 35, 22), (bs.Year, bs.Month, bs.Day, bs.Hour, bs.Minute, bs.Second));
        Assert.Equal(DayOfWeek.Wednesday, bs.DayOfWeek);
        Assert.True(bs.BsDayNumber > 0);
        Assert.True(bs.Ticks > 0);
    }

    [Fact]
    public void ArithmeticExamples()
    {
        var bs = new NepaliDateTime(2083, 8, 9);
        Assert.Equal("2083-08-10", bs.AddDays(1).ToString());
        Assert.Equal("2083-09-09", bs.AddMonths(1).ToString());
        Assert.Equal("2084-08-09", bs.AddYears(1).ToString());
        Assert.Equal(TimeSpan.TicksPerHour, bs.AddTicks(TimeSpan.TicksPerHour).TimeOfDay.Ticks);
    }

    [Fact]
    public void ComparisonExamples()
    {
        var first = new NepaliDateTime(2083, 8, 9);
        var second = new NepaliDateTime(2083, 8, 10);
        Assert.True(first < second);
        Assert.False(first == second);
        Assert.Equal(-1, first.CompareTo(second));
    }

    [Fact]
    public void TithiExamples()
    {
        var bs = new NepaliDateTime(2083, 8, 9);
        int tithi = bs.GetTithiAtSunrise();
        Assert.InRange(tithi, 1, 30);
        Assert.False(string.IsNullOrWhiteSpace(TithiCalculator.Name(tithi)));
        Assert.False(string.IsNullOrWhiteSpace(TithiCalculator.Name(tithi, nepali: true)));
        _ = bs.IsPurnima;
        _ = bs.IsAmavasya;
    }
}
