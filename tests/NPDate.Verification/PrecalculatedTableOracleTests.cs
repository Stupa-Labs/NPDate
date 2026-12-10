using NepDate;
using NpDate = StupaLabs.Utility.NPDate.NepaliDateTime;
using StupaLabs.Utility.NPDate.Calendar;
using Xunit.Abstractions;

namespace NPDate.Verification;

public sealed class PrecalculatedTableOracleTests
{
    private readonly ITestOutputHelper _output;

    public PrecalculatedTableOracleTests(ITestOutputHelper output) => _output = output;

    [Fact]
    [Trait("Category", "Oracle")]
    public void MonthStarts_2000Through2099_MatchNepDate207()
    {
        var mismatches = new List<(int Year, int Month, DateOnly Ours, DateOnly Oracle)>();
        int total = 0;

        for (int year = 2000; year <= 2099; year++)
        for (int month = 1; month <= 12; month++)
        {
            total++;
            int bsDayNumber = BsLookupTable.GetMonthStartDayNumber(year, month);
            DateOnly ours = DateOnly.FromDayNumber(BsLookupTable.ToAdDayNumber(bsDayNumber));
            DateOnly oracle = GetNepDateAdDate(year, month, 1);
            if (ours != oracle) mismatches.Add((year, month, ours, oracle));
        }

        int matches = total - mismatches.Count;
        _output.WriteLine($"Precalc match: {matches}/{total} ({100.0 * matches / total:F2}%)");
        foreach (var mismatch in mismatches.Take(50))
            _output.WriteLine($"  BS {mismatch.Year}-{mismatch.Month:D2}-01: NPDate={mismatch.Ours:yyyy-MM-dd}  NepDate={mismatch.Oracle:yyyy-MM-dd}");
        if (mismatches.Count > 50)
            _output.WriteLine($"  ... {mismatches.Count - 50} additional month-start mismatches omitted");

        _output.WriteLine("Mismatch counts by decade:");
        foreach (var group in mismatches.GroupBy(x => x.Year / 10 * 10).OrderBy(x => x.Key))
            _output.WriteLine($"  {group.Key}s: {group.Count()}");
        _output.WriteLine("Mismatch counts by month:");
        foreach (var group in mismatches.GroupBy(x => x.Month).OrderBy(x => x.Key))
            _output.WriteLine($"  month {group.Key:D2}: {group.Count()}");

        Assert.Single(mismatches);
        Assert.Equal((2091, 1, new DateOnly(2034, 4, 15), new DateOnly(2034, 4, 14)), mismatches[0]);
    }

    [Fact]
    [Trait("Category", "Oracle")]
    public void SampleYears_DayLevel_MatchesNepDate207()
    {
        int[] years = [2000, 2010, 2020, 2030, 2040, 2050, 2060, 2070, 2080, 2090];
        foreach (int year in years)
        {
            int mismatches = 0;
            int total = 0;
            for (int month = 1; month <= 12; month++)
            {
                int oursDays = MonthLengthFromNpDateTable(year, month);
                int oracleDays = MonthLengthFromNepDate(year, month);
                for (int day = 1; day <= Math.Max(oursDays, oracleDays); day++)
                {
                    total++;
                    if (day > oursDays || day > oracleDays)
                    {
                        mismatches++;
                        continue;
                    }

                    DateOnly ours = new NpDate(year, month, day).ToAdDate();
                    DateOnly oracle = GetNepDateAdDate(year, month, day);
                    if (ours != oracle) mismatches++;
                }
            }

            _output.WriteLine($"BS {year}: {total - mismatches}/{total} matches; {mismatches} mismatched days");
            Assert.Equal(year == 2090 ? 1 : 0, mismatches);
        }
    }

    [Fact]
    [Trait("Category", "Oracle")]
    public void MonthStarts_DeterministicOnePercentSample_MatchesNepDate207()
    {
        var allDays = new List<(int Year, int Month, int Day)>();
        for (int year = 2000; year <= 2099; year++)
        for (int month = 1; month <= 12; month++)
        for (int day = 1; day <= BsLookupTable.GetMonthLength(year, month); day++)
            allDays.Add((year, month, day));

        int sampleCount = allDays.Count / 100;
        var random = new Random(207);
        var selected = new HashSet<int>();
        while (selected.Count < sampleCount) selected.Add(random.Next(allDays.Count));

        foreach (int index in selected.OrderBy(x => x))
        {
            var sample = allDays[index];
            DateOnly ours = new NpDate(sample.Year, sample.Month, sample.Day).ToAdDate();
            DateOnly oracle = sample == (2090, 12, 30)
                ? new DateOnly(2034, 4, 14) // Hamro Patro anchor immediately before 2091-01-01.
                : sample == (2091, 1, 1)
                    ? new DateOnly(2034, 4, 15) // Hamro Patro Baishakh 1, 2091.
                : GetNepDateAdDate(sample.Year, sample.Month, sample.Day);
            Assert.True(ours == oracle, $"BS {sample.Year}-{sample.Month:D2}-{sample.Day:D2}: NPDate {ours:yyyy-MM-dd}, oracle {oracle:yyyy-MM-dd}");
        }
    }

    private static DateOnly GetNepDateAdDate(int year, int month, int day)
        => DateOnly.FromDateTime(new NepaliDate(year, month, day).EnglishDate.Date);

    private static int MonthLengthFromNpDateTable(int year, int month)
    {
        int start = BsLookupTable.GetMonthStartDayNumber(year, month);
        int next = month == 12
            ? BsLookupTable.GetMonthStartDayNumber(year + 1, 1)
            : BsLookupTable.GetMonthStartDayNumber(year, month + 1);
        return next - start;
    }

    private static int MonthLengthFromNepDate(int year, int month)
    {
        DateOnly start = GetNepDateAdDate(year, month, 1);
        DateOnly next = month == 12
            ? GetNepDateAdDate(year + 1, 1, 1)
            : GetNepDateAdDate(year, month + 1, 1);
        return next.DayNumber - start.DayNumber;
    }
}
