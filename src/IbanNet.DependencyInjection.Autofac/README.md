Autofac IoC container integration for IbanNet; [IbanNet](https://github.com/skwasjer/IbanNet) provides an IBAN validator and parser.

## Available services

This library registers the following services:

- `IIbanValidator`
- `IIbanGenerator`
- `IIbanParser`

## Example

Register IbanNet services:

```csharp
container.RegisterIbanNet();
```

Or register IbanNet services with configuration:

```csharp
container
    .RegisterIbanNet(opts => opts
        .UseRegistryProvider(new SwiftRegistryProvider())
        .WithRule<MyCustomRule>()
    );
```

By default, the configured registry is assigned to `IbanRegistry.Current` when resolved. For 6.x source compatibility, pass `preserveStaticValidator: true` to preserve the existing static configuration, including the legacy `Iban.Validator`.

## Other info

- [Changelog](https://github.com/skwasjer/IbanNet/blob/main/CHANGELOG.md)
- [IbanNet supported countries](https://github.com/skwasjer/IbanNet/blob/main/SupportedCountries.md)
- [Fiddle](https://dotnetfiddle.net/JeGa9x)

### Contributions

Please check out the [contribution guidelines](https://github.com/skwasjer/IbanNet/blob/main/CONTRIBUTING.md).
