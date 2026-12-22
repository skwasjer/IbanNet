using IbanNet;
using IbanNet.Validation.Results;
using IbanNet.Validation.Rules;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ConfiguredRuleSpec : DiSpec
{
    private IIbanValidationRule _rule = default!;
    protected ConfiguredRuleSpec(IDependencyInjectionFixture fixture) : base(fixture)
    {
    }

    protected override void Given()
    {
        _rule = Substitute.For<IIbanValidationRule>();
        _rule.Validate(Arg.Any<ValidationRuleContext>()).Returns(ValidationRuleResult.Success);
        Fixture.AddValidationRule(_rule);
    }

    [Fact]
    public void When_validating_it_should_use_the_registered_rule()
    {
        const string iban = "NL91ABNA0417164300";

        // Act
        ValidationResult result = Subject.GetRequiredService<IIbanValidator>().Validate(iban);

        // Assert
        result.IsValid.Should().BeTrue();
        _rule.Received(1).Validate(Arg.Is<ValidationRuleContext>(context => context.Value == iban));
    }
}
