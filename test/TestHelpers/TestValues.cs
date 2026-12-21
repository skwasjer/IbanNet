using System;
using System.Linq;
using IbanNet.Registry;
using IbanNet.Registry.Patterns;

namespace TestHelpers;

public static class TestValues
{
    public const string ValidIban = "AD1200012030200359100100";
    public const string ValidIbanPartitioned = "AD12 0001 2030 2003 5910 0100";
    public const string ValidIbanPartitionedAndWithLowercase = "ad12 0001 2030 2003 5910 0100";
    public const string InvalidIban = "__INVALID_IBAN";
    public const string IbanForCustomRuleFailure = "CUSTOMRULEFAILURE";
    public const string IbanForCustomRuleException = "CUSTOMRULEEXCEPTION";

    public static IbanCountry CreateUsCountry(Func<IEnumerable<PatternToken>, Pattern> createPattern)
    {
        PatternToken[] patternTokens =
        [
            new(AsciiCategory.UppercaseLetter, 2),
            new(AsciiCategory.Digit, 2),
            new(AsciiCategory.Digit, 4),
            new(AsciiCategory.Digit, 4),
            new(AsciiCategory.AlphaNumeric, 12)
        ];

        return new IbanCountry("US")
        {
            Iban = new PatternDescriptor(createPattern(patternTokens)),
            Bban = new PatternDescriptor(createPattern(patternTokens.Skip(2).Take(3)), 4),
            Bank = new PatternDescriptor(createPattern(patternTokens.Skip(2).Take(1)), 4),
            Branch = new PatternDescriptor(createPattern(patternTokens.Skip(3).Take(1)), 8)
        };
    }
}
