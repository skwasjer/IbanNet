using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using IbanNet.Internal;
using IbanNet.Registry;

namespace IbanNet;

/// <summary>
/// Provides parsing of international bank account numbers into an <see cref="Iban" />.
/// </summary>
public sealed class IbanParser : IIbanParser
#if USE_SPANS
    , IIbanSpanParser
#endif
{
    private readonly IbanValidator _ibanValidator;

    /// <summary>
    /// Initializes a new instance of the <see cref="IbanParser" /> class using specified <paramref name="registry" />.
    /// </summary>
    /// <param name="registry">The registry.</param>
    public IbanParser(IIbanRegistry registry)
    {
        if (registry is null)
        {
            throw new ArgumentNullException(nameof(registry));
        }

        _ibanValidator = new IbanValidator(registry);
    }

    /// <inheritdoc />
    public Iban Parse(string value)
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (TryParse(value, out Iban? iban, out ValidationResult validationResult, out Exception? exceptionThrown))
        {
            return iban;
        }

        return ThrowFormatException(value, validationResult, exceptionThrown);
    }

    /// <inheritdoc />
    public bool TryParse(string? value, [NotNullWhen(true)] out Iban? iban)
    {
        return TryParse(value, out iban, out _, out _);
    }

#if USE_SPANS
    Iban IIbanSpanParser.Parse(ReadOnlySpan<char> value)
    {
        if (TryParse(value, out Iban? iban, out ValidationResult validationResult, out Exception? exceptionThrown))
        {
            return iban;
        }

        return ThrowFormatException(value.ToString(), validationResult, exceptionThrown);
    }

    bool IIbanSpanParser.TryParse(ReadOnlySpan<char> value, [NotNullWhen(true)] out Iban? iban)
    {
        return TryParse(value, out iban, out _, out _);
    }
#endif

    private static Iban ThrowFormatException(string value, ValidationResult validationResult, Exception? exceptionThrown)
    {
        string errorMessage = validationResult.Error is null || string.IsNullOrEmpty(validationResult.Error.ErrorMessage)
            ? string.Format(CultureInfo.CurrentCulture, Resources.IbanFormatException_The_value_0_is_not_a_valid_IBAN, value)
            : validationResult.Error.ErrorMessage;

        if (exceptionThrown is not null)
        {
            throw new IbanFormatException(errorMessage, exceptionThrown);
        }

        throw new IbanFormatException(errorMessage, validationResult);
    }

    private bool TryParse(
#if USE_SPANS
        ReadOnlySpan<char> value,
#else
        string? value,
#endif
        [NotNullWhen(true)] out Iban? iban,
        out ValidationResult validationResult,
        [MaybeNullWhen(false)] out Exception? exceptionThrown)
    {
        iban = null;
        exceptionThrown = null;

#if USE_SPANS
        string normalizedValue = InputNormalization.Normalize(value).ToString();
#else
        string? normalizedValue = InputNormalization.NormalizeOrNull(value);
#endif

        try
        {
            validationResult = _ibanValidator.Validate(normalizedValue);
        }
        catch (Exception ex)
        {
            validationResult = default;
            exceptionThrown = ex;
            return false;
        }

        if (!validationResult.IsValid)
        {
            return false;
        }

        iban = new Iban(normalizedValue!, validationResult.Country!, true);
        return true;
    }
}
