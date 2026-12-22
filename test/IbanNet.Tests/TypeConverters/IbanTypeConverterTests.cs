using System.ComponentModel;
using System.Globalization;
using IbanNet.Registry;
using IbanNet.Registry.Patterns;
using Newtonsoft.Json;
using TestHelpers;

namespace IbanNet.TypeConverters;

[Collection(nameof(SetsCurrentRegistry))]
public abstract class IbanTypeConverterTests
{
    private readonly IbanTypeConverter _sut;

    protected IbanTypeConverterTests()
    {
        _sut = new IbanTypeConverter();
    }

    [Collection(nameof(SetsCurrentRegistry))]
    public class When_converting_from_string : IbanTypeConverterTests
    {
        [Fact]
        public void Should_be_able()
        {
            _sut.CanConvertFrom(typeof(string)).Should().BeTrue();
        }

        [Fact]
        public void From_valid_iban_string_should_return_parsed_iban()
        {
            // Act
            object? resultObj = _sut.ConvertFrom(TestValues.ValidIban);

            // Assert
            resultObj.Should()
                .NotBeNull()
                .And.BeOfType<Iban>()
                .Which.ToString()
                .Should()
                .Be(TestValues.ValidIban);
        }

        [Fact]
        public void From_invalid_iban_string_should_throw()
        {
            // Act
            Action act = () => _sut.ConvertFrom(TestValues.InvalidIban);

            // Assert
            act.Should().Throw<NotSupportedException>();
        }

        [Fact]
        public void From_null_iban_string_should_return_null()
        {
            string? nullValue = null;

            // Act
            object? resultObj = _sut.ConvertFrom(nullValue!);

            // Assert
            resultObj.Should().BeNull();
        }

        [Fact]
        public void Given_that_parser_can_be_resolved_when_converting_from_string_it_should_prefer_parser_to_current_registry()
        {
            (IbanRegistry currentRegistry, _) = CreateCustomRegistryAndIban();
            IIbanRegistry previousRegistry = IbanRegistry.Current;
            try
            {
                IbanRegistry.Current = currentRegistry;
                ITypeDescriptorContext typeDescriptorContextMock = Substitute.For<ITypeDescriptorContext>();
                typeDescriptorContextMock.GetService(typeof(IIbanParser)).Returns(new IbanParser(IbanRegistry.Default));

                // Act
                object? resultObj = _sut.ConvertFrom(typeDescriptorContextMock, CultureInfo.InvariantCulture, TestValues.ValidIban);

                // Assert
                typeDescriptorContextMock.Received(1).GetService(typeof(IIbanParser));
                typeDescriptorContextMock.DidNotReceive().GetService(typeof(IIbanRegistry));
                Iban result = resultObj.Should().BeOfType<Iban>().Subject;
                result.ToString().Should().Be(TestValues.ValidIban);
                result.Country.Should().BeSameAs(IbanRegistry.Default["AD"]);
            }
            finally
            {
                IbanRegistry.Current = previousRegistry;
            }
        }

        [Fact]
        public void Given_that_registry_can_be_resolved_when_converting_from_string_it_should_prefer_registry_to_current_registry()
        {
            (IbanRegistry currentRegistry, _) = CreateCustomRegistryAndIban();
            IIbanRegistry previousRegistry = IbanRegistry.Current;
            try
            {
                IbanRegistry.Current = currentRegistry;
                ITypeDescriptorContext typeDescriptorContextMock = Substitute.For<ITypeDescriptorContext>();
                typeDescriptorContextMock.GetService(typeof(IIbanParser)).Returns(null);
                typeDescriptorContextMock.GetService(typeof(IIbanRegistry)).Returns(IbanRegistry.Default);

                // Act
                object? resultObj = _sut.ConvertFrom(typeDescriptorContextMock, CultureInfo.InvariantCulture, TestValues.ValidIban);

                // Assert
                typeDescriptorContextMock.Received(1).GetService(typeof(IIbanParser));
                typeDescriptorContextMock.Received(1).GetService(typeof(IIbanRegistry));
                Iban result = resultObj.Should().BeOfType<Iban>().Subject;
                result.ToString().Should().Be(TestValues.ValidIban);
                result.Country.Should().BeSameAs(IbanRegistry.Default["AD"]);
            }
            finally
            {
                IbanRegistry.Current = previousRegistry;
            }
        }

        [Fact]
        public void Given_that_current_registry_contains_custom_country_when_converting_from_string_it_should_parse_iban()
        {
            (IbanRegistry registry, Iban expected) = CreateCustomRegistryAndIban();
            IIbanRegistry previousRegistry = IbanRegistry.Current;
            try
            {
                IbanRegistry.Current = registry;

                // Act
                object? resultObj = _sut.ConvertFrom(expected.ToString());

                // Assert
                resultObj.Should().Be(expected);
                ((Iban)resultObj).Country.Should().BeSameAs(registry["US"]);
            }
            finally
            {
                IbanRegistry.Current = previousRegistry;
            }
        }

        [Fact]
        public void When_legacy_validator_is_configured_it_should_be_used_for_conversion()
        {
            IIbanValidator validator = Substitute.For<IIbanValidator>();
            validator.Validate(TestValues.ValidIban).Returns(new ValidationResult
            {
                AttemptedValue = TestValues.ValidIban,
                Country = IbanRegistry.Default[TestValues.ValidIban.Substring(0, 2)]
            });

#pragma warning disable CS0618
            Iban.Validator = validator;
#pragma warning restore CS0618
            try
            {
                // Act
                object? result = _sut.ConvertFrom(TestValues.ValidIban);

                // Assert
                result.Should().BeOfType<Iban>();
                validator.Received(1).Validate(TestValues.ValidIban);
            }
            finally
            {
#pragma warning disable CS0618
                Iban.Validator = null;
#pragma warning restore CS0618
            }
        }
    }

    [Collection(nameof(SetsCurrentRegistry))]
    public class When_converting_to_string : IbanTypeConverterTests
    {
        private readonly Iban _iban;

        public When_converting_to_string()
        {
            _iban = new IbanParser(IbanRegistry.Default).Parse(TestValues.ValidIban);
        }

        [Fact]
        public void Should_be_able()
        {
            _sut.CanConvertTo(typeof(string)).Should().BeTrue();
        }

        [Fact]
        public void To_string_should_return_flat_formatted_iban()
        {
            // Act
            object? resultObj = _sut.ConvertTo(_iban, typeof(string));

            // Assert
            resultObj.Should()
                .NotBeNull()
                .And.BeOfType<string>()
                .Which.Should()
                .Be(TestValues.ValidIban);
        }
    }

    public class When_querying_for_converter_via_typeDescriptor : IbanTypeConverterTests
    {
        [Fact]
        public void Should_return_custom_typeConverter()
        {
            // Act
            TypeConverter typeConverter = TypeDescriptor.GetConverter(typeof(Iban));

            // Assert
            typeConverter.Should().BeOfType<IbanTypeConverter>();
        }
    }

    [Collection(nameof(SetsCurrentRegistry))]
    public class When_json_converting
    {
        [Fact]
        public void It_should_succeed()
        {
            Iban bankAccountNumber1 = new IbanParser(IbanRegistry.Default).Parse(TestValues.ValidIban);
            string json = JsonConvert.SerializeObject(bankAccountNumber1);

            json.Should().Be($"\"{TestValues.ValidIban}\"");

            Iban? bankAccountNumber2 = JsonConvert.DeserializeObject<Iban>(json);
            bankAccountNumber1.Should().Be(bankAccountNumber2);
        }
    }

    protected static (IbanRegistry Registry, Iban Iban) CreateCustomRegistryAndIban()
    {
        IbanCountry country = TestValues.CreateUsCountry(tokens => new TestPattern(tokens));
        var registry = new IbanRegistry
        {
            Providers = { new IbanRegistryListProvider([country]) }
        };

        return (registry, new IbanGenerator(registry, seed: 1).Generate("US"));
    }
}
