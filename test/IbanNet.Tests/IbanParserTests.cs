using IbanNet.Registry;
using IbanNet.Registry.Patterns;
using IbanNet.Validation.Results;
using IbanNet.Validation.Rules;
using TestHelpers;

namespace IbanNet;

public class IbanParserTests
{
    private readonly IbanParser _sut;

    protected IbanParserTests()
    {
        _sut = new IbanParser(IbanRegistry.Default);
    }

    public class Integration
    {
        private readonly IbanParser _sut;

        public Integration()
        {
            _sut = new IbanParser(IbanRegistry.Default);
        }

        [Theory]
        [InlineData(null, typeof(ArgumentNullException))]
        [InlineData("", typeof(IbanFormatException))]
        [InlineData("AD12000120359100100", typeof(IbanFormatException))]
        [InlineData("Invalid", typeof(IbanFormatException))]
        public void Given_invalid_value_when_parsing_it_should_throw(string? attemptedIbanValue, Type expectedExceptionType)
        {
            // Act
            Action act = () => _sut.Parse(attemptedIbanValue!);

            // Assert
            act.Should()
                .Throw<Exception>()
                .Which.Should()
                .BeOfType(expectedExceptionType);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("AD12000120359100100")]
        [InlineData("Invalid")]
        public void Given_invalid_value_when_trying_parsing_it_should_not_throw_and_return_false(string? attemptedIbanValue)
        {
            // Act
            Func<bool> act = () => _sut.TryParse(attemptedIbanValue, out _);

            // Assert
            act.Should().NotThrow().Which.Should().BeFalse();
        }
    }

    public class When_creating_instance
    {
        [Fact]
        public void With_null_registry_it_should_throw()
        {
            IIbanRegistry? registry = null;

            // Act
            Func<IbanParser> parser = () => new IbanParser(registry!);

            // Assert
            parser.Should()
                .Throw<ArgumentNullException>()
                .WithParameterName(nameof(registry));
        }
    }

    public class When_parsing_iban : IbanParserTests
    {
#if USE_SPANS
        [Fact]
        public void Given_valid_span_with_whitespace_and_lowercase_when_parsing_it_should_return_normalized_iban()
        {
            IIbanSpanParser parser = _sut;

            // Act
            Iban actual = parser.Parse("nl91 ABNA 0417 1643 00".AsSpan());

            // Assert
            actual.ToString().Should().Be("NL91ABNA0417164300");
        }

        [Fact]
        public void Given_invalid_span_when_trying_to_parse_it_should_return_false()
        {
            IIbanSpanParser parser = _sut;

            // Act
            bool actual = parser.TryParse(TestValues.InvalidIban.AsSpan(), out Iban? iban);

            // Assert
            actual.Should().BeFalse();
            iban.Should().BeNull();
        }

        [Fact]
        public void Given_invalid_span_when_parsing_it_should_throw_with_validation_result()
        {
            IIbanSpanParser parser = _sut;

            // Act
            Action act = () => parser.Parse(TestValues.InvalidIban.AsSpan());

            // Assert
            act.Should().Throw<IbanFormatException>()
                .Which.Result!.Value.AttemptedValue.Should().Be(TestValues.InvalidIban);
        }

        [Fact]
        public void Given_custom_registry_when_parsing_span_it_should_use_that_registry()
        {
            IbanCountry us = TestValues.CreateUsCountry(tokens => new TestPattern(tokens));
            var registry = new IbanRegistry([new IbanRegistryListProvider([us])]);
            IIbanSpanParser parser = new IbanParser(registry);
            string value = new IbanGenerator(registry, seed: 1).Generate("US").ToString();

            // Act
            Iban actual = parser.Parse(value.AsSpan());

            // Assert
            actual.Country.Should().BeSameAs(us);
        }
#endif

        [Fact]
        public void With_null_value_should_throw()
        {
            string? value = null;

            // Act
            Action act = () => _sut.Parse(value!);

            // Assert
            act.Should()
                .Throw<ArgumentNullException>("the provided value was null")
                .WithParameterName(nameof(value));
        }

        [Fact]
        public void With_invalid_value_should_throw()
        {
            // Act
            Action act = () => _sut.Parse(TestValues.InvalidIban);

            // Assert
            IbanFormatException ex = act.Should().Throw<IbanFormatException>("the provided value was invalid").Which;
            ex.Result.Should().BeEquivalentTo(new ValidationResult
            {
                Error = new IllegalCountryCodeCharactersResult(0),
                AttemptedValue = TestValues.InvalidIban
            });
            ex.InnerException.Should().BeNull();
            ex.Message.Should().Be(Resources.IllegalCountryCodeCharactersResult);
        }

        [Theory]
        [InlineData("NL91 ABNA 0417 1643 00")]
        [InlineData("NL91\tABNA\t0417\t1643\t00")]
        [InlineData(" NL91 ABNA041 716 4300 ")]
        [InlineData("nl91 ABNA041716\t4300")]
        public void Given_that_iban_contains_whitespace_or_lowercase_when_parsing_it_should_succeed(string iban)
        {
            const string expectedNormalizedIban = "NL91ABNA0417164300";

            // Act
            Iban actual = _sut.Parse(iban);

            // Assert
            actual.ToString().Should().Be(expectedNormalizedIban);
        }

        [Fact]
        public void Given_valid_iban_with_long_whitespace_padding_when_parsing_it_should_succeed()
        {
            const string expectedNormalizedIban = "NL91ABNA0417164300";
            string padding = new(' ', Iban.MaxLength * 2);
            string iban = padding + "nl91 abna 0417 1643 00" + padding;

            // Act
            Iban actual = _sut.Parse(iban);

            // Assert
            actual.ToString().Should().Be(expectedNormalizedIban);
        }

        [Fact]
        public void With_valid_value_should_return_iban()
        {
            Iban? iban = null;

            // Act
            Action act = () => iban = _sut.Parse(TestValues.ValidIban);

            // Assert
            act.Should().NotThrow<IbanFormatException>();
            iban.Should()
                .NotBeNull("the value should be parsed")
                .And.BeOfType<Iban>()
                .Which.ToString()
                .Should()
                .Be(TestValues.ValidIban, "the returned value should match the provided value");
        }

        [Fact]
        public void With_custom_validation_rule_it_should_not_apply_the_rule_while_parsing()
        {
            IIbanValidationRule customRule = Substitute.For<IIbanValidationRule>();
            customRule.Validate(Arg.Any<ValidationRuleContext>()).Returns(new ErrorResult("Custom message"));

            // Act
            ValidationResult customValidationResult = new IbanValidator(IbanRegistry.Default, [customRule]).Validate(TestValues.ValidIban);
            Iban actual = _sut.Parse(TestValues.ValidIban);

            // Assert
            customValidationResult.IsValid.Should().BeFalse();
            actual.ToString().Should().Be(TestValues.ValidIban);
        }
    }

    public class When_trying_to_parse_iban : IbanParserTests
    {
        [Fact]
        public void With_null_value_should_return_false()
        {
            // Act
            bool actual = _sut.TryParse(null, out Iban? iban);

            // Assert
            actual.Should().BeFalse("the provided value was null which is not valid");
            iban.Should().BeNull("parsing did not succeed");
        }

        [Fact]
        public void With_invalid_value_should_return_false()
        {
            // Act
            bool actual = _sut.TryParse(TestValues.InvalidIban, out Iban? iban);

            // Assert
            actual.Should().BeFalse("the provided value was invalid");
            iban.Should().BeNull("parsing did not succeed");
        }

        [Fact]
        public void With_valid_value_should_pass()
        {
            // Act
            bool actual = _sut.TryParse(TestValues.ValidIban, out Iban? iban);

            // Assert
            actual.Should().BeTrue("the provided value was valid");
            iban.Should()
                .NotBeNull()
                .And.BeOfType<Iban>()
                .Which.ToString()
                .Should()
                .Be(TestValues.ValidIban);
        }
    }
}
