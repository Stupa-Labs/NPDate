using StupaLabs.Utility.NPDate;
using Xunit;

namespace StupaLabs.Utility.NPDate.Tests.Fixtures;

[Trait("Category", "Fixture")]
public sealed class CalendarFixtureTests
{
    [Fact]
    public void VerifiedDates_MatchExpectedAdDates()
    {
        Assert.Equal(55, CalendarFixtures.VerifiedDates.Length);
        foreach (var fixture in CalendarFixtures.VerifiedDates)
        {
            var bs = new NepaliDateTime(fixture.bsY, fixture.bsM, fixture.bsD);
            Assert.Equal(fixture.ad, bs.ToAdDate());
        }
    }

    [Fact]
    public void HamroPatroDates_MatchPublishedAnchors()
    {
        Assert.Equal(15, CalendarFixtures.CrossVerifiedHamroPatro.Length);
        foreach (var fixture in CalendarFixtures.CrossVerifiedHamroPatro)
        {
            var bs = new NepaliDateTime(fixture.bsY, fixture.bsM, fixture.bsD);
            Assert.Equal(fixture.ad, bs.ToAdDate());
        }
    }

    [Fact]
    public void HamroPatro2090MonthStarts_MatchPublishedCalendar()
    {
        Assert.Equal(12, CalendarFixtures.HamroPatro2090MonthStarts.Length);
        for (int month = 1; month <= 12; month++)
        {
            var bs = new NepaliDateTime(2090, month, 1);
            Assert.Equal(CalendarFixtures.HamroPatro2090MonthStarts[month - 1], bs.ToAdDate());
        }

        Assert.Equal(365, new DateOnly(2034, 4, 15).DayNumber
            - CalendarFixtures.HamroPatro2090MonthStarts[0].DayNumber);
    }

    [Fact]
    [Trait("Category", "Anomaly")]
    public void BS_2090_Override_Matches_Hamro_Patro()
    {
        var expected = new (int year, int month, DateOnly ad)[]
        {
            (2090, 1, new DateOnly(2033, 4, 15)),
            (2090, 2, new DateOnly(2033, 5, 15)),
            (2090, 3, new DateOnly(2033, 6, 16)),
            (2090, 4, new DateOnly(2033, 7, 17)),
            (2090, 5, new DateOnly(2033, 8, 18)),
            (2090, 6, new DateOnly(2033, 9, 18)),
            (2090, 7, new DateOnly(2033, 10, 18)),
            (2090, 8, new DateOnly(2033, 11, 17)),
            (2090, 9, new DateOnly(2033, 12, 17)),
            (2090, 10, new DateOnly(2034, 1, 15)),
            (2090, 11, new DateOnly(2034, 2, 14)),
            (2090, 12, new DateOnly(2034, 3, 16)),
            (2091, 1, new DateOnly(2034, 4, 15))
        };

        Assert.Equal(13, expected.Length);
        foreach (var (year, month, ad) in expected)
            Assert.Equal(ad, new NepaliDateTime(year, month, 1).ToAdDate());
    }
}
