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
    /// <param name="preserveStaticValidator"><see langword="true" /> to preserve <see cref="Iban.Validator" /> and <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace them with the configured services.</param>
    /// <returns>The container builder so that additional calls can be chained.</returns>
    public static ContainerBuilder RegisterIbanNet(this ContainerBuilder containerBuilder, bool preserveStaticValidator = false)
    {
        return RegisterIbanNet(containerBuilder, _ => { }, preserveStaticValidator);
    }

    /// <summary>
    /// Registers IbanNet services using specified options builder.
    /// </summary>
    /// <param name="containerBuilder">The container builder.</param>
    /// <param name="configure">The options builder.</param>
    /// <param name="preserveStaticValidator"><see langword="true" /> to preserve <see cref="Iban.Validator" /> and <see cref="IbanRegistry.Current" />, or <see langword="false" /> to replace them with the configured services.</param>
    /// <returns>The container builder so that additional calls can be chained.</returns>
#pragma warning disable S1133 // Retained for compatibility until the legacy builder API is removed in vNext.
    [Obsolete("Use RegisterIbanNet(preserveStaticValidator) and register IIbanRegistryProvider and IIbanValidationRule services instead. This overload will be removed in a future major release.")]
#pragma warning restore S1133
    public static ContainerBuilder RegisterIbanNet(this ContainerBuilder containerBuilder, Action<IIbanNetOptionsBuilder> configure, bool preserveStaticValidator = false)
    {
        if (containerBuilder is null)
        {
            throw new ArgumentNullException(nameof(containerBuilder));
        }

        if (configure is null)
        {
            throw new ArgumentNullException(nameof(configure));
        }

        var module = new IbanNetModule(preserveStaticValidator);
        var builder = new AutofacIbanNetOptionsBuilder(module);
        configure(builder);
        containerBuilder.RegisterModule(module);
        return containerBuilder;
    }
}

#pragma warning restore CS0618