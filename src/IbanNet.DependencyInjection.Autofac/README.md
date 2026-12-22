Autofac IoC container integration for IbanNet; [IbanNet](https://github.com/skwasjer/IbanNet) provides an IBAN validator and parser.

## Available services

`RegisterIbanNet()` registers `IIbanValidator`, `IIbanGenerator`, `IIbanParser`, and `IIbanRegistry`. On the `net10.0` and `netstandard2.1` assets, it also registers `IIbanSpanParser` as the same parser singleton as `IIbanParser`.

## Registry providers

Register providers directly with Autofac. They are combined in registration order; if providers define the same country code, the first provider wins. Register them before the registry is first resolved. Provider registrations may be added before or after `RegisterIbanNet()`:

```csharp
container.RegisterIbanNet();
container.RegisterType<CustomRegistryProvider>().As<IIbanRegistryProvider>();
```

Register multiple providers in the order you want them combined:

```csharp
container.RegisterIbanNet();
container.RegisterType<PreferredRegistryProvider>().As<IIbanRegistryProvider>();
container.RegisterType<AdditionalRegistryProvider>().As<IIbanRegistryProvider>();
```

If both providers define the same country code, `PreferredRegistryProvider` takes precedence.

The built-in providers are `SwiftRegistryProvider` and `WikipediaRegistryProvider`. If no direct registry or provider is configured, Swift is used as the fallback; explicitly registering any provider disables that fallback. Wikipedia is an optional add-on and does not conform to the official specification, so use it at your own risk. `PreferredRegistryProvider` and `AdditionalRegistryProvider` above are illustrative user-defined providers, not built-in IbanNet types.

## Validation rules

Register custom rules directly with Autofac. Built-in rules run first, followed by custom rules in registration order. Register rules before the validator is first resolved:

```csharp
container.RegisterIbanNet();
container.RegisterType<CustomRule>().As<IIbanValidationRule>();
```

## Direct registry

A directly registered `IIbanRegistry` is exclusive with provider registrations and any other configured direct registry; conflicting sources throw an `InvalidOperationException` when activated.

Direct registries may be registered before or after `RegisterIbanNet()`; Autofac’s activation hook validates conflicts.[^current-registry]

## Migrating from v6.x

The options and builder APIs (`IbanValidatorOptions`, `IIbanNetOptionsBuilder`, and the configure overload) are removed in vNext/7.0. Replace `UseRegistryProvider(...)` with `IIbanRegistryProvider` service registrations, and replace `WithRule(...)` with `IIbanValidationRule` registrations. `UseRegistry(...)` becomes a direct `IIbanRegistry` registration, which cannot be combined with provider registrations.

```csharp
container.RegisterIbanNet();
container.RegisterType<CustomRegistryProvider>().As<IIbanRegistryProvider>();
container.RegisterType<CustomRule>().As<IIbanValidationRule>();
```

Provider and rule registrations retain their container registration order; the first provider for a duplicate country code wins. Built-in validation rules run before custom rules.

[^current-registry]: By default, the active registry is assigned to `IbanRegistry.Current` when resolved. Pass `preserveCurrentRegistry: true` to `RegisterIbanNet()` to leave the existing value unchanged.

## Other info

- [Changelog](https://github.com/skwasjer/IbanNet/blob/main/CHANGELOG.md)
- [IbanNet supported countries](https://github.com/skwasjer/IbanNet/blob/main/SupportedCountries.md)
- [Fiddle](https://dotnetfiddle.net/JeGa9x)

### Contributions

Please check out the [contribution guidelines](https://github.com/skwasjer/IbanNet/blob/main/CONTRIBUTING.md).
