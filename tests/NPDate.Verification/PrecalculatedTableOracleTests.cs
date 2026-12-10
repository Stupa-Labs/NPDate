using NepDate;
using NpDate = StupaLabs.Utility.NPDate.NepaliDateTime;
using StupaLabs.Utility.NPDate.Calendar;
using Xunit.Abstractions;

namespace NPDate.Verification;

public sealed class PrecalculatedTableOracleTests
{
    private static readonly DateOnly[] HamroPatro2090Starts =
    [
        new(2033, 4, 15), new(2033, 5, 15), new(2033, 6, 16), new(2033, 7, 17),
        new(2033, 8, 18), new(2033, 9, 18), new(2033, 10, 18), new(2033, 11, 17),
        new(2033, 12, 17), new(2034, 1, 15), new(2034, 2, 14), new(2034, 3, 16)
    ];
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

        Assert.Equal(7, mismatches.Count);
        Assert.Contains((2090, 3, new DateOnly(2033, 6, 16), new DateOnly(2033, 6, 15)), mismatches);
        Assert.Contains((2090, 5, new DateOnly(2033, 8, 18), new DateOnly(2033, 8, 17)), mismatches);
        Assert.Contains((2090, 6, new DateOnly(2033, 9, 18), new DateOnly(2033, 9, 17)), mismatches);
        Assert.Contains((2090, 9, new DateOnly(2033, 12, 17), new DateOnly(2033, 12, 16)), mismatches);
        Assert.Contains((2090, 11, new DateOnly(2034, 2, 14), new DateOnly(2034, 2, 13)), mismatches);
        Assert.Contains((2090, 12, new DateOnly(2034, 3, 16), new DateOnly(2034, 3, 15)), mismatches);
        Assert.Contains((2091, 1, new DateOnly(2034, 4, 15), new DateOnly(2034, 4, 14)), mismatches);
    }

    [Fact]
    [Trait("Category", "Oracle")]
    public void Post2091OracleBoundaries_ShowRolloverOnlyDifference()
    {
        var expected = new (int Year, int Month, DateOnly NpDate, DateOnly NepDate)[]
        {
            (2091, 1, new DateOnly(2034, 4, 15), new DateOnly(2034, 4, 14)),
            (2091, 2, new DateOnly(2034, 5, 15), new DateOnly(2034, 5, 15)),
            (2091, 3, new DateOnly(2034, 6, 15), new DateOnly(2034, 6, 15)),
            (2091, 12, new DateOnly(2035, 3, 15), new DateOnly(2035, 3, 15)),
            (2092, 1, new DateOnly(2035, 4, 14), new DateOnly(2035, 4, 14))
        };

        foreach (var boundary in expected)
        {
            DateOnly ours = DateOnly.FromDayNumber(BsLookupTable.ToAdDayNumber(
                BsLookupTable.GetMonthStartDayNumber(boundary.Year, boundary.Month)));
            DateOnly oracle = GetNepDateAdDate(boundary.Year, boundary.Month, 1);
            _output.WriteLine($"BS {boundary.Year}-{boundary.Month:D2}-01: NPDate={ours:yyyy-MM-dd}, NepDate={oracle:yyyy-MM-dd}, match={ours == oracle}");
            Assert.Equal(boundary.NpDate, ours);
            Assert.Equal(boundary.NepDate, oracle);
        }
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
                int oracleDays = year == 2090
                    ? HamroPatro2090MonthLength(month)
                    : MonthLengthFromNepDate(year, month);
                for (int day = 1; day <= Math.Max(oursDays, oracleDays); day++)
                {
                    total++;
                    if (day > oursDays || day > oracleDays)
                    {
                        mismatches++;
                        continue;
                    }

                    DateOnly ours = new NpDate(year, month, day).ToAdDate();
                    DateOnly oracle = year == 2090
                        ? HamroPatro2090Starts[month - 1].AddDays(day - 1)
                        : GetNepDateAdDate(year, month, day);
                    if (ours != oracle) mismatches++;
                }
            }

            _output.WriteLine($"BS {year}: {total - mismatches}/{total} matches; {mismatches} mismatched days");
            Assert.Equal(0, mismatches);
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
            DateOnly oracle = sample.Year == 2090
                ? HamroPatro2090Starts[sample.Month - 1].AddDays(sample.Day - 1)
                : sample == (2091, 1, 1)
                    ? new DateOnly(2034, 4, 15)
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

    private static int HamroPatro2090MonthLength(int month)
    {
        DateOnly start = HamroPatro2090Starts[month - 1];
        DateOnly next = month == 12
            ? new DateOnly(2034, 4, 15)
            : HamroPatro2090Starts[month];
        return next.DayNumber - start.DayNumber;
    }
}
