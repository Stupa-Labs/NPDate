using BenchmarkDotNet.Attributes;

namespace NPDate.Benchmarks;

/// <summary>
/// Reference points for context — .NET primitives we're competing with.
/// </summary>
[MemoryDiagnoser]
[SimpleJob(warmupCount: 3, iterationCount: 5)]
public class ReferenceBenchmarks
{
    private readonly DateOnly _adDate = new(2025, 4, 14);
    private readonly DateTime _adDt = new(2025, 4, 14, 9, 37, 22, DateTimeKind.Unspecified);

    [Benchmark(Baseline = true)]
    public int DateOnly_Year() => _adDate.Year;

    [Benchmark]
    public DateOnly DateOnly_AddDays() => _adDate.AddDays(1);

    [Benchmark]
    public DateOnly DateOnly_FromDateTime() => DateOnly.FromDateTime(_adDt);

    [Benchmark]
    public DateTime DateTime_FromDateOnly() => _adDate.ToDateTime(TimeOnly.MinValue);
}