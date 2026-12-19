#nullable enable
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;

namespace IbanNet.Benchmark.VersionComparison;

internal class PrevVersionComparingConfig : ManualConfig
{
    private const string PrevIbanNetVersion = "5.19.2";

    private static readonly Runtime[] AvailableRuntimes = [CoreRuntime.Core10_0, CoreRuntime.Core80, ClrRuntime.Net48];

    public PrevVersionComparingConfig()
    {
        UnionRule = ConfigUnionRule.AlwaysUseLocal;
        Add(DefaultConfig.Instance);
        Orderer = new RuntimeOrderer();

        List<Runtime> runtimes = AvailableRuntimes.GetRequestedRuntimes(Environment.GetCommandLineArgs(), CoreRuntime.Latest);
        foreach (Runtime runtime in runtimes)
        {
            string runtimeId = runtime.MsBuildMoniker.Replace(".", string.Empty);

            AddJob(Job.ShortRun
                .WithRuntime(runtime)
                .WithMsBuildArguments($"/p:IbanNetVersion={PrevIbanNetVersion}")
                .WithId($"v{PrevIbanNetVersion}-{runtimeId}")
                .AsBaseline());

            AddJob(Job.ShortRun
                .WithRuntime(runtime)
                .WithMsBuildArguments("/p:IbanNetVersion=current")
                .WithId($"current-{runtimeId}"));
        }
    }
}
