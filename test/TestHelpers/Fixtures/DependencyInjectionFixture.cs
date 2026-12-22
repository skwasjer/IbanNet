using IbanNet.Registry;
using IbanNet.Validation.Rules;

namespace TestHelpers.Fixtures;

/// <summary>
/// Base fixture for testing IbanNet registrations.
/// </summary>
/// <typeparam name="TContainerBuilder"></typeparam>
/// <typeparam name="TContainer"></typeparam>
public abstract class DependencyInjectionFixture<TContainerBuilder, TContainer> : IDependencyInjectionFixture
{
    private readonly Lazy<TContainerBuilder> _containerBuilder;

    protected DependencyInjectionFixture()
    {
        _containerBuilder = new Lazy<TContainerBuilder>(CreateContainerBuilder);
    }

    /// <summary>
    /// Creates the DI container builder.
    /// </summary>
    protected abstract TContainerBuilder CreateContainerBuilder();

    /// <summary>
    /// Creates the DI container from the provided <paramref name="containerBuilder" />.
    /// </summary>
    protected abstract TContainer CreateContainer(TContainerBuilder containerBuilder);

    /// <summary>
    /// Creates an adapter around specified DI <paramref name="container" />.
    /// </summary>
    protected abstract ServiceResolver CreateAdapter(TContainer container);

    /// <summary>
    /// Registers a registry provider in the container.
    /// </summary>
    protected abstract void RegisterRegistryProvider(TContainerBuilder containerBuilder, IIbanRegistryProvider provider);

    protected abstract void RegisterValidationRule(TContainerBuilder containerBuilder, IIbanValidationRule rule);

    public void AddRegistryProvider(IIbanRegistryProvider provider)
    {
        RegisterRegistryProvider(_containerBuilder.Value, provider);
    }

    public void AddValidationRule(IIbanValidationRule rule)
    {
        RegisterValidationRule(_containerBuilder.Value, rule);
    }

    public ServiceResolver Build()
    {
        return CreateAdapter(CreateContainer(_containerBuilder.Value));
    }
}

public sealed class ServiceResolver
{
    private readonly Func<Type, object?> _getService;

    public ServiceResolver(Func<Type, object?> getService)
    {
        _getService = getService ?? throw new ArgumentNullException(nameof(getService));
    }

    public T? GetService<T>()
        where T : class
    {
        return GetService(typeof(T)) as T;
    }

    public object? GetService(Type serviceType)
    {
        return _getService(serviceType);
    }

    public T GetRequiredService<T>()
        where T : class
    {
        return GetService<T>() ?? throw new InvalidOperationException($"Failed to resolve {typeof(T)}.");
    }
}