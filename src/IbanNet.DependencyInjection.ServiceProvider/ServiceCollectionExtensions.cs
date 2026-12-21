using System.ComponentModel;
using IbanNet.Registry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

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

        services.AddOptions();

        services.TryAddSingleton<DependencyResolverAdapter, ServiceProviderDependencyResolverAdapter>();
        services.TryAddSingleton<IIbanRegistry>(s =>
        {
            IIbanRegistry registry = s.GetRequiredService<IOptions<IbanValidatorOptions>>().Value.Registry;
            if (!preserveCurrentRegistry)
            {
                IbanRegistry.Current = registry;
            }

            return registry;
        });
        services.TryAddSingleton<IIbanParser>(s => new IbanParser(s.GetRequiredService<IIbanRegistry>()));
        services.TryAddSingleton<IIbanGenerator, IbanGenerator>();
        services.TryAddSingleton<IIbanValidator>(s =>
        {
            IbanValidatorOptions options = s.GetRequiredService<IOptions<IbanValidatorOptions>>().Value;
            return new IbanValidator(options);
        });

        return services;
    }

    /// <summary>
    /// Registers IbanNet services using specified options builder.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">The options builder.</param>
    /// <returns>The service collection extended with IbanNet services.</returns>
    public static IServiceCollection AddIbanNet(this IServiceCollection services, Action<IIbanNetOptionsBuilder> configure)
    {
        return services.AddIbanNet(configure, false);
    }

    /// <summary>
    /// Registers IbanNet services using specified options builder.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">The options builder.</param>
    /// <param name="preserveCurrentRegistry"><see langword="true" /> to preserve <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace it with the configured registry.</param>
    /// <returns>The service collection extended with IbanNet services.</returns>
    public static IServiceCollection AddIbanNet(this IServiceCollection services, Action<IIbanNetOptionsBuilder> configure, bool preserveCurrentRegistry)
    {
        if (configure is null)
        {
            throw new ArgumentNullException(nameof(configure));
        }

        services.AddIbanNet(preserveCurrentRegistry);

        var builder = new MicrosoftDependencyInjectionIbanNetOptionsBuilder(services);
        configure(builder);

        return services;
    }
}