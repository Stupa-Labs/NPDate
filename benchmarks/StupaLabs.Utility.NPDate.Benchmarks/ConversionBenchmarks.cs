using BenchmarkDotNet.Attributes;
using StupaLabs.Utility.NPDate;
using StupaLabs.Utility.NPDate.Calendar;

namespace NPDate.Benchmarks;

/// <summary>
/// Core conversion and component-access benchmarks.
/// Target: 2–3 ns, 0 B allocated on every method except ToString().
/// </summary>
[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, iterationCount: 5)]
public class ConversionBenchmarks
{
    private readonly DateOnly _adDate = new(2025, 4, 14);           // BS 2082-01-01
    private readonly DateTime _adDt = new(2025, 4, 14, 9, 37, 22, DateTimeKind.Unspecified);
    private readonly NepaliDateTime _bsDt = new(2082, 1, 1, 9, 37, 22);

    // ─────────────────────────────────────────────────────────────
    //  AD → BS
    // ─────────────────────────────────────────────────────────────

    [Benchmark(Baseline = true)]
    public NepaliDateTime FromAdDate()
        => NepaliDateTime.FromAdDate(_adDate);

    [Benchmark]
    public NepaliDateTime FromDateTime()
        => NepaliDateTime.FromDateTime(_adDt);

    // ─────────────────────────────────────────────────────────────
    //  BS → AD
    // ─────────────────────────────────────────────────────────────

    [Benchmark]
    public DateOnly ToAdDate()
        => _bsDt.ToAdDate();

    [Benchmark]
    public DateTime ToDateTime()
        => _bsDt.ToDateTime();

    // ─────────────────────────────────────────────────────────────
    //  Component access
    // ─────────────────────────────────────────────────────────────

    [Benchmark]
    public int Year() => _bsDt.Year;

    [Benchmark]
    public int Month() => _bsDt.Month;

    [Benchmark]
    public int Day() => _bsDt.Day;

    [Benchmark]
    public DayOfWeek DayOfWeek() => _bsDt.DayOfWeek;

    [Benchmark]
    public long Ticks() => _bsDt.Ticks;

    // ─────────────────────────────────────────────────────────────
    //  Arithmetic
    // ─────────────────────────────────────────────────────────────

    [Benchmark]
    public NepaliDateTime AddDays() => _bsDt.AddDays(1);

    [Benchmark]
    public NepaliDateTime AddMonths() => _bsDt.AddMonths(1);

    // ─────────────────────────────────────────────────────────────
    //  Comparison
    // ─────────────────────────────────────────────────────────────

    [Benchmark]
    public bool Equals() => _bsDt.Equals(new NepaliDateTime(2082, 1, 1, 9, 37, 22));

    [Benchmark]
    public int CompareTo() => _bsDt.CompareTo(new NepaliDateTime(2082, 2, 1));
}