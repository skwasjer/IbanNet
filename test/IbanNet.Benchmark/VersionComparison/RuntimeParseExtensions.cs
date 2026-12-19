#nullable enable
using BenchmarkDotNet.Environments;

namespace IbanNet.Benchmark.VersionComparison;

internal static class RuntimeParseExtensions
{
    public static List<Runtime> GetRequestedRuntimes(this IEnumerable<Runtime> availableRuntimes, string[] args, Runtime defaultRuntime)
    {
        if (availableRuntimes is null)
        {
            throw new ArgumentNullException(nameof(availableRuntimes));
        }

        if (defaultRuntime is null)
        {
            throw new ArgumentNullException(nameof(defaultRuntime));
        }

        Runtime[] availableRuntimeArray = [.. availableRuntimes];

        var runtimes = new List<Runtime>();

        foreach (string moniker in GetRuntimeMonikers(args))
        {
            Runtime? runtime = availableRuntimeArray.FirstOrDefault(candidate => MatchesMoniker(moniker, candidate));
            if (runtime is not null && !runtimes.Contains(runtime))
            {
                runtimes.Add(runtime);
            }
        }

        if (runtimes.Count == 0)
        {
            runtimes.Add(defaultRuntime);
        }

        return runtimes;
    }

    private static IEnumerable<string> GetRuntimeMonikers(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], "--runtimes", StringComparison.OrdinalIgnoreCase)
             || string.Equals(args[i], "-r", StringComparison.OrdinalIgnoreCase))
            {
                for (i++; i < args.Length && !args[i].StartsWith("-", StringComparison.OrdinalIgnoreCase); i++)
                {
                    yield return args[i];
                }

                yield break;
            }

            const string runtimesPrefix = "--runtimes=";
            if (args[i].StartsWith(runtimesPrefix, StringComparison.OrdinalIgnoreCase))
            {
                foreach (string moniker in args[i].Substring(runtimesPrefix.Length).Split(','))
                {
                    if (!string.IsNullOrWhiteSpace(moniker))
                    {
                        yield return moniker;
                    }
                }

                yield break;
            }
        }
    }

    private static bool MatchesMoniker(string moniker, Runtime runtime)
    {
        return MonikersEqual(moniker, runtime.RuntimeMoniker.ToString())
         || MonikersEqual(moniker, runtime.MsBuildMoniker);
    }

    private static bool MonikersEqual(string left, string right)
    {
        return string.Equals(NormalizeMoniker(left), NormalizeMoniker(right), StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeMoniker(string moniker)
    {
        return moniker.Replace(".", string.Empty).Replace("_", string.Empty);
    }
}
