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
    /// <returns>The container builder so that additional calls can be chained.</returns>
    public static ContainerBuilder RegisterIbanNet(this ContainerBuilder containerBuilder)
    {
        return containerBuilder.RegisterIbanNet(false);
    }

    /// <summary>
    /// Registers IbanNet services.
    /// </summary>
    /// <param name="containerBuilder">The container builder.</param>
    /// <param name="preserveCurrentRegistry"><see langword="true" /> to preserve <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace it with the configured registry.</param>
    /// <returns>The container builder so that additional calls can be chained.</returns>
    public static ContainerBuilder RegisterIbanNet(this ContainerBuilder containerBuilder, bool preserveCurrentRegistry)
    {
        if (containerBuilder is null)
        {
            throw new ArgumentNullException(nameof(containerBuilder));
        }

        containerBuilder.RegisterModule(new IbanNetModule(preserveCurrentRegistry));
        return containerBuilder;
    }

}
