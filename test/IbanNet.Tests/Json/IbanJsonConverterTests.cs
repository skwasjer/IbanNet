#if NET5_0_OR_GREATER
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using IbanNet.Registry;
using IbanNet.Registry.Patterns;
using TestHelpers;

namespace IbanNet.Json;

[Collection(nameof(SetsCurrentRegistry))]
public class IbanJsonConverterTests
{
    [Fact]
    public void When_creating_default_instance_it_should_use_current_registry()
    {
        (IbanRegistry registry, Iban expected) = CreateCustomRegistryAndIban();

        IIbanRegistry previousRegistry = IbanRegistry.Current;
        try
        {
            IbanRegistry.Current = registry;
            ReadOnlySpan<byte> buffer = Encoding.UTF8.GetBytes($"\"{expected}\"");
            var reader = new Utf8JsonReader(buffer);
            reader.Read();
            var sut = new IbanJsonConverter();

            // Act
            Iban? actual = sut.Read(ref reader, typeof(Iban), new JsonSerializerOptions());

            // Assert
            actual.Should().Be(expected);
            actual.Country.Should().BeSameAs(registry["US"]);
        }
        finally
        {
            IbanRegistry.Current = previousRegistry;
        }
    }

    [Fact]
    public void Given_that_registry_is_injected_when_reading_it_should_use_parser_with_that_registry()
    {
        (IbanRegistry currentRegistry, _) = CreateCustomRegistryAndIban();
        IIbanRegistry previousRegistry = IbanRegistry.Current;
        try
        {
            IbanRegistry.Current = currentRegistry;
            var parser = new IbanParser(IbanRegistry.Default);
            const string ibanStr = "NL91ABNA0417164300";
            ReadOnlySpan<byte> buffer = Encoding.UTF8.GetBytes($"\"{ibanStr}\"");
            var reader = new Utf8JsonReader(buffer);
            reader.Read();
            var sut = new IbanJsonConverter(parser);

            // Act
            Iban? actual = sut.Read(ref reader, typeof(Iban), new JsonSerializerOptions());

            // Assert
            actual.Should().NotBeNull();
            actual.Country.Should().BeSameAs(IbanRegistry.Default["NL"]);
        }
        finally
        {
            IbanRegistry.Current = previousRegistry;
        }
    }

    [Fact]
    public void Given_that_a_complex_record_has_an_iban_when_deserializing_it_should_equal_expected()
    {
        var parser = new IbanParser(IbanRegistry.Default);

        var payment1 = new Payment(parser.Parse("NL91 ABNA 0417 1643 00"), 100M);
        const string expectedJson = "{\"BankAccountNumber\":\"NL91ABNA0417164300\",\"Amount\":100}";

        // Act
        string json = JsonSerializer.Serialize(payment1);
        Payment? payment2 = JsonSerializer.Deserialize<Payment>(json);

        // Assert
        json.Should().Be(expectedJson);
        payment2.Should().Be(payment1);
    }

    [Fact]
    public void Given_that_a_complex_record_has_a_null_iban_when_deserializing_it_should_equal_expected()
    {
        var payment1 = new Payment(null!, 100M);
        const string expectedJson = "{\"BankAccountNumber\":null,\"Amount\":100}";

        // Act
        string json = JsonSerializer.Serialize(payment1);
        Payment? payment2 = JsonSerializer.Deserialize<Payment>(json);

        // Assert
        json.Should().Be(expectedJson);
        payment2.Should().Be(payment1);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    public void Given_that_json_string_is_blank_when_deserializing_it_should_throw(string value)
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new IbanJsonConverter(new IbanParser(IbanRegistry.Default)));
        string json = JsonSerializer.Serialize(value);

        // Act
        Action act = () => JsonSerializer.Deserialize<Iban>(json, options);

        // Assert
        act.Should()
            .Throw<JsonException>()
            .WithMessage("*empty or whitespace*");
    }

    [Fact]
    public void Given_that_json_string_is_not_a_valid_iban_when_deserializing_it_should_throw_without_exposing_input()
    {
        const string invalidIban = "not-an-iban";
        var options = new JsonSerializerOptions();
        options.Converters.Add(new IbanJsonConverter(new IbanParser(IbanRegistry.Default)));
        string json = JsonSerializer.Serialize(invalidIban);

        // Act
        Action act = () => JsonSerializer.Deserialize<Iban>(json, options);

        // Assert
        act.Should()
            .Throw<JsonException>()
            .WithMessage("*valid IBAN*")
            .Which.Message.Should().NotContain(invalidIban);
    }

    [Theory]
    [MemberData(nameof(WriterNullArgTestCases))]
    public void Given_that_write_argument_is_null_when_writing_it_should_throw(Utf8JsonWriter writer, Iban value, string expectedParamName)
    {
        var sut = new IbanJsonConverter(Substitute.For<IIbanParser>());

        // Act
        Action act = () => sut.Write(writer, value, new JsonSerializerOptions());

        // Assert
        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName(expectedParamName);
    }

    public static IEnumerable<object?[]> WriterNullArgTestCases()
    {
        var writer = new Utf8JsonWriter(Stream.Null);
        object value = RuntimeHelpers.GetUninitializedObject(typeof(Iban));
        yield return [null, value, nameof(writer)];
        yield return [writer, null, nameof(value)];
    }

    public record Payment(Iban BankAccountNumber, decimal Amount);

    private static (IbanRegistry Registry, Iban Iban) CreateCustomRegistryAndIban()
    {
        IbanCountry country = TestValues.CreateUsCountry(tokens => new TestPattern(tokens));
        var registry = new IbanRegistry([new IbanRegistryListProvider([country])]);

        return (registry, new IbanGenerator(registry, seed: 1).Generate("US"));
    }
}
#endif
