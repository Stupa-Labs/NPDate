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
}
