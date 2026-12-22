IbanNet is a .NET library providing functionality to validate and parse an [International Bank Account Number](https://en.wikipedia.org/wiki/International_Bank_Account_Number) also known as IBAN. 

Additionally, IbanNet provides:
- the `Iban` primitive type, which can be used as a drop in replacement for a `string` in your domain. 
- a builder to construct IBAN's from a Basic Bank Account Number (BBAN).
- a generator to assist with (unit) testing.

## Validating IBANs

```csharp
IIbanValidator validator = new IbanValidator();
ValidationResult validationResult = validator.Validate("NL91ABNA0417164300");
if (validationResult.IsValid)
{
    // ..
}
```

## Parsing IBANs

```csharp
Iban iban = Iban.Parse("NL91 ABNA 0417 1643 00");
Console.WriteLine(iban.ToString(IbanFormat.Obfuscated)); // XXXXXXXXXXXXXX4300

if (Iban.TryParse("NL91 ABNA 0417 1643 00", out Iban? parsed))
{
    Console.WriteLine(parsed);
}
```

`Iban.Parse` and `Iban.TryParse` use `IbanRegistry.Current`, which defaults to `IbanRegistry.Default`. Setting it to a custom `IIbanRegistry` changes the registry used by these static methods process-wide.

On the `net10.0` target, generic callers can also use `ISpanParsable<Iban>` to parse a character span. It uses `IbanRegistry.Current`, and its format provider is ignored:

```csharp
static T Parse<T>(ReadOnlySpan<char> value) where T : ISpanParsable<T>
    => T.Parse(value, provider: null);

Iban ibanFromSpan = Parse<Iban>("NL91 ABNA 0417 1643 00".AsSpan());
```

Given a configured `IIbanRegistry` instance named `customRegistry`, pass it to `IbanParser` to select it for that parser without changing `IbanRegistry.Current`:

```csharp
IIbanParser parser = new IbanParser(customRegistry);
if (parser.TryParse("NL91 ABNA 0417 1643 00", out Iban? parsed))
{
    Console.WriteLine(parsed);
}
```

Both approaches perform IBAN parsing with the built-in parsing rules. Use `IIbanValidator` separately when you need application-specific validation rules.

## Other info

- [Changelog](https://github.com/skwasjer/IbanNet/blob/main/CHANGELOG.md)
- [IbanNet supported countries](https://github.com/skwasjer/IbanNet/blob/main/SupportedCountries.md)
- [Fiddle](https://dotnetfiddle.net/JeGa9x)

### Contributions

Please check out the [contribution guidelines](https://github.com/skwasjer/IbanNet/blob/main/CONTRIBUTING.md).
