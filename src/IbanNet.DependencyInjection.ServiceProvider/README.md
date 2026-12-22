`Microsoft.Extensions.DependencyInjection` integration for IbanNet; [IbanNet](https://github.com/skwasjer/IbanNet) provides an IBAN validator and parser.

## Available services

`AddIbanNet()` registers `IIbanValidator`, `IIbanParser`, `IIbanRegistry`, and `IIbanGenerator`. On the `net10.0` and `netstandard2.1` assets, it also registers `IIbanSpanParser` as the same parser singleton as `IIbanParser`.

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

## Migrating from v6.x

The options and builder APIs (`IbanValidatorOptions`, `IIbanNetOptionsBuilder`, and the configure overload) are removed in vNext/7.0. Replace `UseRegistryProvider(...)` with `IIbanRegistryProvider` service registrations, and replace `WithRule(...)` with `IIbanValidationRule` registrations. `UseRegistry(...)` becomes a direct `IIbanRegistry` registration, which cannot be combined with provider registrations.

```csharp
services.AddIbanNet();
services.AddSingleton<IIbanRegistryProvider, CustomRegistryProvider>();
services.AddSingleton<IIbanValidationRule, CustomRule>();
```

Provider and rule registrations retain their container registration order; the first provider for a duplicate country code wins. Built-in validation rules run before custom rules.

[^current-registry]: By default, the active registry is assigned to `IbanRegistry.Current` when resolved. Pass `preserveCurrentRegistry: true` to `AddIbanNet()` to leave the existing value unchanged. A direct registry registered after `AddIbanNet()` can bypass this assignment.

## Other info

- [Changelog](https://github.com/skwasjer/IbanNet/blob/main/CHANGELOG.md)
- [IbanNet supported countries](https://github.com/skwasjer/IbanNet/blob/main/SupportedCountries.md)
- [Fiddle](https://dotnetfiddle.net/JeGa9x)

### Contributions

Please check out the [contribution guidelines](https://github.com/skwasjer/IbanNet/blob/main/CONTRIBUTING.md).
