using IbanNet.Registry;
using IbanNet.Validation.Rules;
using Microsoft.Extensions.DependencyInjection;
using TestHelpers.Fixtures;

namespace IbanNet.DependencyInjection.ServiceProvider.Fixtures;

public class ServiceProviderDependencyInjectionFixture : DependencyInjectionFixture<IServiceCollection, IServiceProvider>
{
    private readonly bool _preserveCurrentRegistry;

    public ServiceProviderDependencyInjectionFixture(bool preserveCurrentRegistry)
    {
        _preserveCurrentRegistry = preserveCurrentRegistry;
    }

    protected override IServiceCollection CreateContainerBuilder()
    {
        return new ServiceCollection().AddIbanNet(_preserveCurrentRegistry);
    }

    protected override void RegisterRegistryProvider(IServiceCollection services, IIbanRegistryProvider provider)
    {
        services.AddSingleton(provider);
    }

    protected override void RegisterValidationRule(IServiceCollection services, IIbanValidationRule rule)
    {
        services.AddSingleton(rule);
    }

    protected override IServiceProvider CreateContainer(IServiceCollection services)
    {
        return services.BuildServiceProvider();
    }

    protected override ServiceResolver CreateAdapter(IServiceProvider container)
    {
        return new ServiceResolver(container.GetService);
    }
}