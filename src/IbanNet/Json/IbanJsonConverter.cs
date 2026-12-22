#if NET10_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
using System.Text.Json;
using System.Text.Json.Serialization;
using IbanNet.Registry;

namespace IbanNet.Json;

/// <summary>
/// A JSON converter for the <see cref="Iban" /> type (and for the System.Text.Json namespace).
/// </summary>
public sealed class IbanJsonConverter : JsonConverter<Iban>
{
    private readonly IIbanParser _ibanParser;

    /// <summary>
    /// Initializes a new instance of the <see cref="IbanJsonConverter" /> class using the <see cref="IbanRegistry.Current" />.
    /// </summary>
    public IbanJsonConverter()
        : this(new IbanParser(IbanRegistry.Current))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IbanJsonConverter" /> class using specified <paramref name="ibanParser" />.
    /// </summary>
    /// <param name="ibanParser"></param>
    // ReSharper disable once MemberCanBePrivate.Global
    public IbanJsonConverter(IIbanParser ibanParser)
    {
        _ibanParser = ibanParser ?? throw new ArgumentNullException(nameof(ibanParser));
    }

    /// <inheritdoc />
    public override Iban? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return null;
        }

        string? strValue = reader.GetString();
        if (string.IsNullOrWhiteSpace(strValue))
        {
            throw new JsonException("An IBAN JSON string cannot be empty or whitespace-only.");
        }

        if (!_ibanParser.TryParse(strValue, out Iban? iban))
        {
            throw new JsonException("The JSON string is not a valid IBAN.");
        }

        return iban;
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Iban value, JsonSerializerOptions options)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        writer.WriteStringValue(value.ToString(IbanFormat.Electronic));
    }
}
#endif
