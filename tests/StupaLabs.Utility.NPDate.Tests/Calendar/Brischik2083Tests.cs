using StupaLabs.Utility.NPDate.Astronomy;
using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

[Trait("Category", "Fixture")]
public class Brischik2083Tests
{
    // Brischik Sankranti 2083 (Sun enters sidereal Scorpio, 210°):
    // Published (Nepal almanac, time supplied in the project directive): 2026-11-17 01:26 NPT = 2026-11-16 19:41 UTC
    // Hamro Patro confirms the civil date: https://www.hamropatro.com/en/calendar/2083/8
    // Correct JD: 2461361.320139 (not 2461361.7403, which is 05:46 UTC)
    private static readonly JulianDay Brischik2083Expected = new(2461361.320139);

    [Fact]
    public void Brischik2083_ExpectedJulianDayMatchesPublishedUtc()
    {
        var actual = Brischik2083Expected.ToDateTime();
        var expected = new DateTime(2026, 11, 16, 19, 41, 0, DateTimeKind.Unspecified);
        Assert.InRange(Math.Abs((actual - expected).TotalSeconds), 0.0, 1.0);
    }

    [Fact]
    public void Brischik2083_CivilDayMatches()
    {
        var start = BsMonthBuilder.GetMonthStart(2083, 8);
        Assert.Equal(new DateOnly(2026, 11, 17), start);
    }
}
