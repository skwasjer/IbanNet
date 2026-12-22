using System.ComponentModel;
using Autofac;
using IbanNet.Registry;

#pragma warning disable CS0618

namespace IbanNet.DependencyInjection.Autofac;

/// <summary>
/// IbanNet dependency injection extensions.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class AutofacRegistrationExtensions
{
    /// <summary>
    /// Registers IbanNet services.
    /// </summary>
    /// <param name="containerBuilder">The container builder.</param>
    /// <param name="preserveCurrentRegistry"><see langword="true" /> to preserve <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace it with the configured registry.</param>
    /// <returns>The container builder so that additional calls can be chained.</returns>
    public static ContainerBuilder RegisterIbanNet(this ContainerBuilder containerBuilder, bool preserveCurrentRegistry = false)
    {
        if (containerBuilder is null)
        {
            throw new ArgumentNullException(nameof(containerBuilder));
        }

        containerBuilder.RegisterModule(new IbanNetModule(preserveCurrentRegistry));
        return containerBuilder;
    }

    /// <summary>
    /// Registers IbanNet services using specified options builder.
    /// </summary>
    /// <param name="containerBuilder">The container builder.</param>
    /// <param name="configure">The options builder.</param>
    /// <param name="preserveCurrentRegistry"><see langword="true" /> to preserve <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace it with the configured registry.</param>
    /// <returns>The container builder so that additional calls can be chained.</returns>
#pragma warning disable S1133 // Retained for compatibility until the legacy builder API is removed in vNext.
    [Obsolete("Use RegisterIbanNet(preserveCurrentRegistry) and register IIbanRegistryProvider and IIbanValidationRule services instead. This overload will be removed in a future major release.")]
#pragma warning restore S1133
    public static ContainerBuilder RegisterIbanNet(this ContainerBuilder containerBuilder, Action<IIbanNetOptionsBuilder> configure, bool preserveCurrentRegistry = false)
    {
        if (containerBuilder is null)
        {
            throw new ArgumentNullException(nameof(containerBuilder));
        }

        if (configure is null)
        {
            throw new ArgumentNullException(nameof(configure));
        }

        var module = new IbanNetModule(preserveCurrentRegistry);
        var builder = new AutofacIbanNetOptionsBuilder(module);
        configure(builder);
        containerBuilder.RegisterModule(module);
        return containerBuilder;
    }
}

#pragma warning restore CS0618