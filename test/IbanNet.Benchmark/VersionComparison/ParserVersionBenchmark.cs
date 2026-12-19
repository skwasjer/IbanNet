#nullable enable
using BenchmarkDotNet.Attributes;
using IbanNet.Registry;

namespace IbanNet.Benchmark.VersionComparison;

[MarkdownExporterAttribute.GitHub]
[MemoryDiagnoser]
[Config(typeof(PrevVersionComparingConfig))]
public class ParserVersionBenchmark
{
    private IbanParser _parser = null!;

    public static IEnumerable<Args> GetTestCases()
    {
        const string iban = "NL91ABNA0417164300";
        yield return new Args("Valid", iban);

        string lowerIban = iban.ToLowerInvariant();
        yield return new Args("Lowercase, grouped", $"{lowerIban.Substring(0, 6)} {lowerIban.Substring(6)}");
        yield return new Args("Lowercase, irregular whitespace", $"\t{lowerIban.Substring(0, 4)}\t {lowerIban.Substring(4, 4)} \t{lowerIban.Substring(8)}\t");

        char[] invalidChecksum = iban.ToCharArray();
        invalidChecksum[2] = invalidChecksum[2] == '0' ? '1' : '0';
        yield return new Args("Invalid checksum", new string(invalidChecksum));
        yield return new Args("Unknown country", $"ZZ{iban.Substring(2)}");
        yield return new Args("Invalid length", iban.Substring(0, iban.Length - 1));
        yield return new Args("Unexpected punctuation", iban.Insert(6, "-"));
    }

    [GlobalSetup]
    public void GlobalSetup()
    {
        _parser = new IbanParser(IbanRegistry.Default);
    }

    [Benchmark]
    [ArgumentsSource(nameof(GetTestCases))]
    public void Parse(Args testCase)
    {
        try
        {
            _parser.Parse(testCase.Iban);
        }
        catch (IbanFormatException)
        {
        }
    }

    public sealed class Args
    {
        public Args(string name, string iban)
        {
            Name = name;
            Iban = iban;
        }

        public string Name { get; }

        public string Iban { get; }

        public override string ToString()
        {
            return Name;
        }
    }
}
