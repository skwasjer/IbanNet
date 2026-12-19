#nullable enable
using System.Collections.Immutable;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace IbanNet.Benchmark.VersionComparison;

internal sealed class RuntimeOrderer : IOrderer
{
    private readonly DefaultOrderer _defaultOrderer = new(SummaryOrderPolicy.FastestToSlowest, MethodOrderPolicy.Alphabetical);

    public bool SeparateLogicalGroups => _defaultOrderer.SeparateLogicalGroups;

    public IEnumerable<BenchmarkCase> GetExecutionOrder(ImmutableArray<BenchmarkCase> benchmarkCases, IEnumerable<BenchmarkLogicalGroupRule>? order = null)
    {
        return _defaultOrderer.GetExecutionOrder(benchmarkCases, order);
    }

    public IEnumerable<BenchmarkCase> GetSummaryOrder(ImmutableArray<BenchmarkCase> benchmarkCases, Summary summary)
    {
        return _defaultOrderer.GetSummaryOrder(benchmarkCases, summary);
    }

    public string GetHighlightGroupKey(BenchmarkCase benchmarkCase)
    {
        return _defaultOrderer.GetHighlightGroupKey(benchmarkCase);
    }

    public string GetLogicalGroupKey(ImmutableArray<BenchmarkCase> allBenchmarksCases, BenchmarkCase benchmarkCase)
    {
        string runtimeMoniker = benchmarkCase.Job.Environment.Runtime!.MsBuildMoniker;
        return $"{_defaultOrderer.GetLogicalGroupKey(allBenchmarksCases, benchmarkCase)}-{runtimeMoniker}";
    }

    public IEnumerable<IGrouping<string, BenchmarkCase>> GetLogicalGroupOrder(IEnumerable<IGrouping<string, BenchmarkCase>> logicalGroups, IEnumerable<BenchmarkLogicalGroupRule>? order = null)
    {
        return _defaultOrderer.GetLogicalGroupOrder(logicalGroups, order);
    }
}
