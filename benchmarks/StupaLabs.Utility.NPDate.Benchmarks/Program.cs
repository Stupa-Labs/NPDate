using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;

namespace NPDate.Benchmarks;

public static class Program
{
    public static void Main(string[] args)
    {
        // Usage: dotnet run -c Release -- [--fast|--full]
        var config = args.Contains("--fast")
            ? DefaultConfig.Instance
                .AddJob(Job.ShortRun.WithToolchain(InProcessEmitToolchain.Instance))
            : DefaultConfig.Instance;

        BenchmarkSwitcher
            .FromAssembly(typeof(Program).Assembly)
            .Run(args, config);
    }
}