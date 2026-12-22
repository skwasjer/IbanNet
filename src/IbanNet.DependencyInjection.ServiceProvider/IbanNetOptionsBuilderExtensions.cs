using System.ComponentModel;
using IbanNet.Validation.Rules;
using Microsoft.Extensions.DependencyInjection;

#pragma warning disable CS0618

namespace IbanNet.DependencyInjection.ServiceProvider;

/// <summary>
/// Extensions for <see cref="IIbanNetOptionsBuilder" />.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
#pragma warning disable S1133 // Retained for compatibility until the legacy builder API is removed in vNext.
[Obsolete("Register IIbanRegistryProvider and IIbanValidationRule services instead. These extensions will be removed in a future major release.")]
#pragma warning restore S1133
public static class IbanNetOptionsBuilderExtensions
{
    /// <summary>
    /// Registers a handler to configure the options when the builder executes.
    /// </summary>
    /// <param name="builder">The builder instance.</param>
    /// <param name="configure">The handler that is called when configuring the options.</param>
    /// <returns>The <see cref="IIbanNetOptionsBuilder" /> so that additional calls can be chained.</returns>
    public static IIbanNetOptionsBuilder Configure(this IIbanNetOptionsBuilder builder, Action<IServiceProvider, IbanValidatorOptions> configure)
    {
        if (builder is null)
        {
            throw new ArgumentNullException(nameof(builder));
        }

        if (configure is null)
        {
            throw new ArgumentNullException(nameof(configure));
        }

        return builder.Configure(
            (adapter, options) => configure(adapter.GetRequiredService<IServiceProvider>(), options)
        );
    }

    /// <summary>
    /// Registers a custom validation rule that is executed after built-in validation has passed.
    /// </summary>
    /// <typeparam name="T">The type of the validation rule.</typeparam>
    /// <param name="builder">The builder instance.</param>
    /// <param name="implementationFactory">The factory returning a new instance of the rule.</param>
    /// <returns>The <see cref="IIbanNetOptionsBuilder" /> so that additional calls can be chained.</returns>
    public static IIbanNetOptionsBuilder WithRule<T>(this IIbanNetOptionsBuilder builder, Func<IServiceProvider, T> implementationFactory)
        where T : class, IIbanValidationRule
    {
        if (builder is null)
        {
            throw new ArgumentNullException(nameof(builder));
        }

        if (implementationFactory is null)
        {
            throw new ArgumentNullException(nameof(implementationFactory));
        }

        return Configure(builder,
            (services, options) => options.Rules.Add(
                implementationFactory(services.GetRequiredService<IServiceProvider>())
            )
        );
    }
}

#pragma warning restore CS0618