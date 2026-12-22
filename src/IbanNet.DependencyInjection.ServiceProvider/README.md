`Microsoft.Extensions.DependencyInjection` integration for IbanNet; [IbanNet](https://github.com/skwasjer/IbanNet) provides an IBAN validator and parser.

## Available services

`AddIbanNet()` registers `IIbanValidator`, `IIbanParser`, `IIbanRegistry`, and `IIbanGenerator`.

## Registry providers

Register providers directly with the container. They are combined in registration order; if providers define the same country code, the first provider wins. Register them before the registry is first resolved. Providers may be registered before or after `AddIbanNet()`:

```csharp
services.AddIbanNet();
services.AddSingleton<IIbanRegistryProvider, CustomRegistryProvider>();
```

Register multiple providers in the order you want them combined:

```csharp
services.AddIbanNet();
services.AddSingleton<IIbanRegistryProvider, PreferredRegistryProvider>();
services.AddSingleton<IIbanRegistryProvider, AdditionalRegistryProvider>();
```

If both providers define the same country code, `PreferredRegistryProvider` takes precedence.

The built-in providers are `SwiftRegistryProvider` and `WikipediaRegistryProvider`. If no direct registry or provider is configured, Swift is used as the fallback; explicitly registering any provider disables that fallback. Wikipedia is an optional add-on and does not conform to the official specification, so use it at your own risk. `PreferredRegistryProvider` and `AdditionalRegistryProvider` above are illustrative user-defined providers, not built-in IbanNet types.

## Validation rules

Register custom rules directly with the container. Built-in rules run first, followed by custom rules in registration order. Register rules before the validator is first resolved:

```csharp
services.AddIbanNet();
services.AddSingleton<IIbanValidationRule, CustomRule>();
```

## Direct registry

A directly registered `IIbanRegistry` is exclusive with provider registrations and any other configured direct registry; conflicting sources throw `InvalidOperationException` when the registry is activated.

Register a direct registry **before** `AddIbanNet()` so the extension can wrap it:

```csharp
services.AddSingleton<IIbanRegistry, CustomRegistry>();
services.AddIbanNet();
```

A direct registry registered after `AddIbanNet()` becomes the last Microsoft DI registration and can override the active service without conflict validation.[^current-registry]

## Migrating from the obsolete builder

The configure/builder overload remains operational but is obsolete. Move provider and rule configuration to service registrations:

```csharp
// Still supported during the compatibility period.
services.AddIbanNet(options => options
    .UseRegistryProvider(new CustomRegistryProvider())
    .WithRule<CustomRule>());
```

Legacy provider configuration composes before container-registered providers, so the first-provider-wins behavior follows that combined order. Built-in rules run first, then legacy rules, then container-registered rules in registration order; explicitly supplied duplicates are retained. The options and builder APIs are planned for removal in vNext/7.0.

[^current-registry]: By default, the active registry is assigned to `IbanRegistry.Current` when resolved, and the configured validator is assigned to `Iban.Validator` when resolved. Pass `preserveStaticValidator: true` to `AddIbanNet()` to preserve the existing static configuration. A direct registry registered after `AddIbanNet()` can bypass the current-registry assignment.

## Other info

- [Changelog](https://github.com/skwasjer/IbanNet/blob/main/CHANGELOG.md)
- [IbanNet supported countries](https://github.com/skwasjer/IbanNet/blob/main/SupportedCountries.md)
- [Fiddle](https://dotnetfiddle.net/JeGa9x)

### Contributions

Please check out the [contribution guidelines](https://github.com/skwasjer/IbanNet/blob/main/CONTRIBUTING.md).
