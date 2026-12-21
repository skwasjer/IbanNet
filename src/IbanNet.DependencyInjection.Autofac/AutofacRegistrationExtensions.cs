using System.ComponentModel;
using Autofac;
using IbanNet.Registry;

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
        return RegisterIbanNet(containerBuilder, _ => { }, preserveCurrentRegistry);
    }

    /// <summary>
    /// Registers IbanNet services using specified options builder.
    /// </summary>
    /// <param name="containerBuilder">The container builder.</param>
    /// <param name="configure">The options builder.</param>
    /// <param name="preserveCurrentRegistry"><see langword="true" /> to preserve <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace it with the configured registry.</param>
    /// <returns>The container builder so that additional calls can be chained.</returns>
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