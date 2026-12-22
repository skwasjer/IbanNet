using System.ComponentModel;
using IbanNet.Registry;
using IbanNet.Validation.Rules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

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
    /// <param name="preserveCurrentRegistry"><see langword="true" /> to preserve <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace it with the configured registry.</param>
    /// <returns>The service collection extended with IbanNet services.</returns>
    public static IServiceCollection AddIbanNet(this IServiceCollection services, bool preserveCurrentRegistry)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        AddRegistryRegistration(services, preserveCurrentRegistry);
        services.TryAddSingleton<IbanParser>();
        services.TryAddSingleton<IIbanParser>(s => s.GetRequiredService<IbanParser>());
#if USE_SPANS
        services.TryAddSingleton<IIbanSpanParser>(s => s.GetRequiredService<IbanParser>());
#endif
        services.TryAddSingleton<IIbanGenerator, IbanGenerator>();
        services.TryAddSingleton<IIbanValidator>(s => new IbanValidator(
            s.GetRequiredService<IIbanRegistry>(),
            s.GetServices<IIbanValidationRule>()));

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
        IIbanRegistryProvider[] registeredProviders = serviceProvider.GetServices<IIbanRegistryProvider>().ToArray();
        IIbanRegistry registry = registeredProviders.Length == 0
            ? IbanRegistry.Default
            : new IbanRegistry(registeredProviders);

        return SetCurrentRegistry(registry, preserveCurrentRegistry);
    }

    private static IIbanRegistry CreateDirectRegistry(
        IServiceProvider serviceProvider,
        ServiceDescriptor[] descriptors,
        bool preserveCurrentRegistry)
    {
        bool hasProviderServices = serviceProvider.GetServices<IIbanRegistryProvider>().Any();

        if (descriptors.Length != 1 || hasProviderServices)
        {
            throw new InvalidOperationException("A directly registered IIbanRegistry cannot be combined with provider services or another direct registry.");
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