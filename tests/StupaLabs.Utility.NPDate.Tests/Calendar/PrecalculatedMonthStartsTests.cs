using StupaLabs.Utility.NPDate.Calendar;
using StupaLabs.Utility.NPDate;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

[Trait("Category", "Fixture")]
public sealed class PrecalculatedMonthStartsTests
{
    [Theory]
    [InlineData(2000, 1943, 4, 14)] // Hamro Patro: https://www.hamropatro.com/en/calendar/2000/1
    [InlineData(2025, 1968, 4, 13)] // Hamro Patro: https://www.hamropatro.com/en/calendar/2025/1
    [InlineData(2050, 1993, 4, 13)] // Hamro Patro override: https://www.hamropatro.com/en/calendar/2050/1
    [InlineData(2075, 2018, 4, 14)] // Hamro Patro: https://www.hamropatro.com/en/calendar/2075/1
    [InlineData(2082, 2025, 4, 14)] // Hamro Patro: https://www.hamropatro.com/en/calendar/2082/1
    [InlineData(2083, 2026, 4, 14)] // Hamro Patro: https://www.hamropatro.com/en/calendar/2083/1
    [InlineData(2099, 2042, 4, 14)] // Hamro Patro: https://www.hamropatro.com/en/calendar/2099/1
    public void BaishakhOne_SpotCheckMatchesHamroPatro(int bsYear, int adYear, int adMonth, int adDay)
        => Assert.Equal(new DateOnly(adYear, adMonth, adDay), BsMonthBuilder.GetMonthStart(bsYear, 1));

    [Fact]
    public void MangsirOne_2083_MatchesHamroPatroCivilDate()
    {
        // Source: https://www.hamropatro.com/en/calendar/2083/8
        Assert.Equal(new DateOnly(2026, 11, 17), BsMonthBuilder.GetMonthStart(2083, 8));
        Assert.Equal(new DateOnly(2026, 11, 24), new NepaliDateTime(2083, 8, 8).ToAdDate());
        Assert.Equal(new DateOnly(2026, 11, 25), new NepaliDateTime(2083, 8, 9).ToAdDate());
    }

    [Theory]
    [Trait("Category", "Fixture")]
    [InlineData(2083, 2026, 4, 14)]
    [InlineData(2087, 2030, 4, 14)]
    [InlineData(2088, 2031, 4, 16)]
    [InlineData(2090, 2033, 4, 15)]
    [InlineData(2091, 2034, 4, 15)]
    public void BaishakhOne_FivePublishedYears_MatchesHamroPatro(int bsYear, int adYear, int adMonth, int adDay)
        => Assert.Equal(new DateOnly(adYear, adMonth, adDay), BsMonthBuilder.GetMonthStart(bsYear, 1));

    [Theory]
    [Trait("Category", "Anomaly")]
    [InlineData(2087, 367)]
    [InlineData(2090, 365)]
    public void PrecalculatedYearLength_MatchesVerifiedBoundaries(int bsYear, int expectedDays)
        => Assert.Equal(expectedDays, BsMonthBuilder.GetYearLength(bsYear));

    [Theory]
    [InlineData(1, 1993, 4, 13)] // https://www.hamropatro.com/en/calendar/2050/1
    [InlineData(2, 1993, 5, 14)] // https://www.hamropatro.com/en/calendar/2050/2
    [InlineData(12, 1994, 3, 14)] // https://www.hamropatro.com/en/calendar/2050/12
    public void Bs2050_OverridesMatchHamroPatro(int month, int year, int adMonth, int adDay)
        => Assert.Equal(new DateOnly(year, adMonth, adDay), BsMonthBuilder.GetMonthStart(2050, month));
}
