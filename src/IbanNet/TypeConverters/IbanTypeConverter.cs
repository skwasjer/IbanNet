using System.ComponentModel;
using System.Globalization;
using IbanNet.Registry;

namespace IbanNet.TypeConverters;

/// <summary>
/// Provides a way of converting an <see cref="Iban" /> from and to other types.
/// </summary>
public sealed class IbanTypeConverter : TypeConverter
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IbanTypeConverter" /> class.
    /// </summary>
    // ReSharper disable once EmptyConstructor
    public IbanTypeConverter()
    {
    }

    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
    {
        return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
    }

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        switch (value)
        {
            case null:
                return null;

            case string strValue:
                IIbanParser parser = GetParser(context);
                if (parser.TryParse(strValue, out Iban? iban))
                {
                    return iban;
                }

                break;
        }

        return base.ConvertFrom(context, culture, value);
    }

    private static IIbanParser GetParser(IServiceProvider? services)
    {
        if (services?.GetService(typeof(IIbanParser)) is IIbanParser parser)
        {
            return parser;
        }

        // Request validator from service provider if available to preserve legacy custom-rule behavior.
        if (services?.GetService(typeof(IIbanValidator)) is IIbanValidator validator)
        {
#pragma warning disable CS0618
            return new IbanParser(validator);
#pragma warning restore CS0618
        }

        if (services?.GetService(typeof(IIbanRegistry)) is IIbanRegistry registry)
        {
            return new IbanParser(registry);
        }

        return Iban.CreateDefaultParser();
    }
}