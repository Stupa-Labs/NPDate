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
}
