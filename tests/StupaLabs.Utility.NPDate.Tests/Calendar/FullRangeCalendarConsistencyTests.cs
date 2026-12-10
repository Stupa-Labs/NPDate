using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;

namespace StupaLabs.Utility.NPDate.Tests.Calendar;

[Collection("FullRangeCalendar")]
[Trait("Category", "Regression")]
public class FullRangeCalendarConsistencyTests
{
    [Fact]
    public void BsAdBs_FullSupportedRange_HasNoFailures()
    {
        var start = new NepaliDateTime(BsLookupTable.MinBsYear, 1, 1);
        for (int day = 0; day < BsLookupTable.TotalDays; day++)
        {
            var input = start.AddDays(day);
            var roundTrip = NepaliDateTime.FromAdDate(input.ToAdDate());
            Assert.Equal(input, roundTrip);
        }
    }

    [Fact]
    public void MonthStartAndDateConversion_FullSupportedRange_Agree()
    {
        for (int year = BsLookupTable.MinBsYear; year <= BsLookupTable.MaxBsYear; year++)
        {
            for (int month = 1; month <= 12; month++)
            {
                var expected = BsMonthBuilder.GetMonthStart(year, month);
                var actual = new NepaliDateTime(year, month, 1).ToAdDate();
                Assert.Equal(expected, actual);
            }
        }
    }
}

[CollectionDefinition("FullRangeCalendar", DisableParallelization = true)]
public sealed class FullRangeCalendarCollection
{
}
