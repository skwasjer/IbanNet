using IbanNet;
using IbanNet.Validation.Rules;
using IbanNet.Validation.Results;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ConfiguredMultipleRulesSpec : DiSpec
{
    private readonly List<string> _executionOrder = [];

    protected ConfiguredMultipleRulesSpec(IDependencyInjectionFixture fixture) : base(fixture)
    {
    }

    protected override void Given()
    {
        IIbanValidationRule firstRule = Substitute.For<IIbanValidationRule>();
        firstRule.Validate(Arg.Any<ValidationRuleContext>())
            .Returns(_ =>
            {
                _executionOrder.Add("first");
                return ValidationRuleResult.Success;
            });
        Fixture.AddValidationRule(firstRule);

        IIbanValidationRule secondRule = Substitute.For<IIbanValidationRule>();
        secondRule.Validate(Arg.Any<ValidationRuleContext>())
            .Returns(_ =>
            {
                _executionOrder.Add("second");
                return ValidationRuleResult.Success;
            });
        Fixture.AddValidationRule(secondRule);
    }

    [Fact]
    public void When_validating_it_should_run_registered_rules_in_order_after_built_in_rules()
    {
        // Act
        ValidationResult result = Subject.GetRequiredService<IIbanValidator>().Validate("NL91ABNA0417164300");

        // Assert
        result.IsValid.Should().BeTrue();
        _executionOrder.Should().Equal("first", "second");
    }
}
