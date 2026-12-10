using StupaLabs.Utility.NPDate;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

public sealed class OracleSampleYearFixtures
{
    // Baishakh 1 dates observed from NepDate v2.0.7 EnglishDate output.
    [Theory]
    [Trait("Category", "Fixture")]
    [InlineData(2000, 1943, 4, 14)]
    [InlineData(2030, 1973, 4, 13)]
    [InlineData(2050, 1993, 4, 13)]
    [InlineData(2080, 2023, 4, 14)]
    [InlineData(2090, 2033, 4, 15)]
    public void BaishakhOne_SampleYear_MatchesNepDateOracle(int bsYear, int adYear, int adMonth, int adDay)
    {
        var bs = new NepaliDateTime(bsYear, 1, 1);
        Assert.Equal(new DateOnly(adYear, adMonth, adDay), bs.ToAdDate());
    }
}
