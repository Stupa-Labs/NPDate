using StupaLabs.Utility.NPDate;

namespace StupaLabs.Utility.NPDate.Tests;

/// <summary>
/// Documents known differences between calendar projections from different sources.
/// </summary>
public sealed class SourceDiscrepancyTests
{
    /// <summary>
    /// Pins the multi-source projection for Jestha 1, 2091, which differs from
    /// Hamro Patro's projected date of 16 May 2034.
    /// </summary>
    [Fact]
    [Trait("Category", "SourceDiscrepancy")]
    public void BS_2091_Jestha_1_Is_15_May_2034_Not_Hamro_16_May()
    {
        Assert.Equal(new DateOnly(2034, 5, 15),
            new NepaliDateTime(2091, 2, 1).ToAdDate());
    }

    /// <summary>BS 2091-01-01 matches Hamro Patro's projected date.</summary>
    [Fact]
    [Trait("Category", "SourceDiscrepancy")]
    public void BS_2091_Baishakh_1_Matches_Hamro_Patro()
    {
        Assert.Equal(new DateOnly(2034, 4, 15),
            new NepaliDateTime(2091, 1, 1).ToAdDate());
    }

    /// <summary>Confirms valid month starts after Jestha remain represented as their own BS months.</summary>
    [Fact]
    [Trait("Category", "SourceDiscrepancy")]
    public void BS_2091_MonthStarts_After_Jestha_Are_Stable()
    {
        for (int month = 3; month <= 12; month++)
        {
            var date = new NepaliDateTime(2091, month, 1);
            Assert.Equal(2091, date.Year);
            Assert.Equal(month, date.Month);
            Assert.Equal(1, date.Day);
        }
    }
}
