using System.ComponentModel;
using IbanNet.Registry;
using IbanNet.Validation.Rules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

#pragma warning disable CS0618

namespace IbanNet.DependencyInjection.ServiceProvider;

/// <summary>
/// IbanNet dependency injection extensions.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers IbanNet services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection extended with IbanNet services.</returns>
    public static IServiceCollection AddIbanNet(this IServiceCollection services)
    {
        return services.AddIbanNet(false);
    }

    /// <summary>
    /// Registers IbanNet services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="preserveStaticValidator"><see langword="true" /> to preserve the existing static configuration; otherwise, update it to use the configured services.</param>
    /// <returns>The service collection extended with IbanNet services.</returns>
    public static IServiceCollection AddIbanNet(this IServiceCollection services, bool preserveStaticValidator)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        services.AddOptions();

        services.TryAddSingleton<DependencyResolverAdapter, ServiceProviderDependencyResolverAdapter>();
        AddRegistryRegistration(services, preserveStaticValidator);
        services.TryAddSingleton<IIbanParser>(s => new IbanParser(s.GetRequiredService<IIbanValidator>()));
        services.TryAddSingleton<IIbanGenerator, IbanGenerator>();
        services.TryAddSingleton<IIbanValidator>(s =>
        {
            IbanValidatorOptions options = s.GetRequiredService<IOptions<IbanValidatorOptions>>().Value;
            IIbanRegistry registry = s.GetRequiredService<IIbanRegistry>();
            var validator = new IbanValidator(registry, options.Rules.Concat(s.GetServices<IIbanValidationRule>()));
            if (!preserveStaticValidator)
            {
                Iban.Validator = validator;
            }

            return validator;
        });

        return services;
    }

    /// <summary>
    /// Registers IbanNet services using specified options builder.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">The options builder.</param>
    /// <returns>The service collection extended with IbanNet services.</returns>
    [Obsolete("Use AddIbanNet() and register IIbanRegistryProvider and IIbanValidationRule services instead. This overload will be removed in a future major release.")]
    public static IServiceCollection AddIbanNet(this IServiceCollection services, Action<IIbanNetOptionsBuilder> configure)
    {
        return services.AddIbanNet(configure, false);
    }

    /// <summary>
    /// Registers IbanNet services using specified options builder.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">The options builder.</param>
    /// <param name="preserveStaticValidator"><see langword="true" /> to preserve the existing static configuration; otherwise, update it to use the configured services.</param>
    /// <returns>The service collection extended with IbanNet services.</returns>
#pragma warning disable S1133 // Retained for compatibility until the legacy builder API is removed in vNext.
    [Obsolete("Use AddIbanNet(preserveStaticValidator) and register IIbanRegistryProvider and IIbanValidationRule services instead. This overload will be removed in a future major release.")]
#pragma warning restore S1133
    public static IServiceCollection AddIbanNet(this IServiceCollection services, Action<IIbanNetOptionsBuilder> configure, bool preserveStaticValidator)
    {
        if (configure is null)
        {
            throw new ArgumentNullException(nameof(configure));
        }

        services.AddIbanNet(preserveStaticValidator);

        var builder = new MicrosoftDependencyInjectionIbanNetOptionsBuilder(services);
        configure(builder);

        return services;
    }

    private static void AddRegistryRegistration(IServiceCollection services, bool preserveCurrentRegistry)
    {
        if (services.Any(descriptor => descriptor.ServiceType == typeof(RegistryRegistrationMarker)))
        {
            return;
        }

        ServiceDescriptor[] directRegistryDescriptors = services
            .Where(descriptor => descriptor.ServiceType == typeof(IIbanRegistry))
            .ToArray();
        foreach (ServiceDescriptor descriptor in directRegistryDescriptors)
        {
            services.Remove(descriptor);
        }

        if (directRegistryDescriptors.Length == 0)
        {
            services.AddSingleton<IIbanRegistry>(serviceProvider => CreateConfiguredRegistry(serviceProvider, preserveCurrentRegistry));
        }
        else
        {
            ServiceLifetime lifetime = directRegistryDescriptors.Length == 1
                ? directRegistryDescriptors[0].Lifetime
                : ServiceLifetime.Singleton;
            services.Add(new ServiceDescriptor(
                typeof(IIbanRegistry),
                serviceProvider => CreateDirectRegistry(serviceProvider, directRegistryDescriptors, preserveCurrentRegistry),
                lifetime
            ));
        }

        services.AddSingleton(RegistryRegistrationMarker.Instance);
    }

    private static IIbanRegistry CreateConfiguredRegistry(IServiceProvider serviceProvider, bool preserveCurrentRegistry)
    {
        IbanValidatorOptions options = serviceProvider.GetRequiredService<IOptions<IbanValidatorOptions>>().Value;
        IIbanRegistry configuredRegistry = options.Registry
            ?? throw new InvalidOperationException("The configured IIbanRegistry cannot be null.");
        IIbanRegistryProvider[] registeredProviders = serviceProvider.GetServices<IIbanRegistryProvider>().ToArray();

        IIbanRegistry registry;
        if (options.RegistryUsesProviderSource)
        {
            IIbanRegistryProvider[] configuredProviders = configuredRegistry.Providers.ToArray();
            registry = registeredProviders.Length == 0
                ? configuredRegistry
                : new IbanRegistry(configuredProviders.Concat(registeredProviders));
        }
        else if (options.RegistryWasExplicitlyConfigured)
        {
            if (registeredProviders.Length > 0)
            {
                throw new InvalidOperationException("A directly configured IIbanRegistry cannot be combined with IIbanRegistryProvider services.");
            }

            registry = configuredRegistry;
        }
        else
        {
            registry = registeredProviders.Length == 0
                ? configuredRegistry
                : new IbanRegistry(registeredProviders);
        }

        return SetCurrentRegistry(registry, preserveCurrentRegistry);
    }

    private static IIbanRegistry CreateDirectRegistry(
        IServiceProvider serviceProvider,
        ServiceDescriptor[] descriptors,
        bool preserveCurrentRegistry)
    {
        IbanValidatorOptions options = serviceProvider.GetRequiredService<IOptions<IbanValidatorOptions>>().Value;
        bool hasProviderServices = serviceProvider.GetServices<IIbanRegistryProvider>().Any();
        bool hasLegacyDirectRegistry = options.RegistryWasExplicitlyConfigured && !options.RegistryUsesProviderSource;

        if (descriptors.Length != 1 || hasProviderServices || options.RegistryUsesProviderSource || hasLegacyDirectRegistry)
        {
            throw new InvalidOperationException("A directly registered IIbanRegistry cannot be combined with provider services, another direct registry, or a separately configured registry.");
        }

        ServiceDescriptor descriptor = descriptors[0];
        IIbanRegistry registry;
        if (descriptor.ImplementationInstance is IIbanRegistry instance)
        {
            registry = instance;
        }
        else if (descriptor.ImplementationFactory is not null)
        {
            registry = descriptor.ImplementationFactory(serviceProvider) as IIbanRegistry
                ?? throw new InvalidOperationException("The IIbanRegistry registration factory returned null or an incompatible service.");
        }
        else if (descriptor.ImplementationType is not null)
        {
            registry = (IIbanRegistry)ActivatorUtilities.GetServiceOrCreateInstance(serviceProvider, descriptor.ImplementationType);
        }
        else
        {
            throw new InvalidOperationException("The IIbanRegistry registration is invalid.");
        }

        return SetCurrentRegistry(registry, preserveCurrentRegistry);
    }

    private static IIbanRegistry SetCurrentRegistry(IIbanRegistry registry, bool preserveCurrentRegistry)
    {
        if (!preserveCurrentRegistry)
        {
            IbanRegistry.Current = registry;
        }

        return registry;
    }

    private sealed class RegistryRegistrationMarker
    {
        public static RegistryRegistrationMarker Instance { get; } = new();
    }
}

#pragma warning restore CS0618