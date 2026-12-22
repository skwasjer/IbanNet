using Autofac;
using IbanNet.Registry;
using IbanNet.Validation.Rules;
using TestHelpers.Fixtures;

namespace IbanNet.DependencyInjection.Autofac.Fixtures;

public class AutofacDependencyInjectionFixture : DependencyInjectionFixture<ContainerBuilder, IComponentContext>
{
    private readonly bool _preserveCurrentRegistry;

    public AutofacDependencyInjectionFixture(bool preserveCurrentRegistry)
    {
        _preserveCurrentRegistry = preserveCurrentRegistry;
    }

    protected override ContainerBuilder CreateContainerBuilder()
    {
        var containerBuilder = new ContainerBuilder();
        containerBuilder.RegisterIbanNet(_preserveCurrentRegistry);
        return containerBuilder;
    }

    protected override void RegisterRegistryProvider(ContainerBuilder containerBuilder, IIbanRegistryProvider provider)
    {
        containerBuilder.RegisterInstance(provider).As<IIbanRegistryProvider>();
    }

    protected override void RegisterValidationRule(ContainerBuilder containerBuilder, IIbanValidationRule rule)
    {
        containerBuilder.RegisterInstance(rule).As<IIbanValidationRule>();
    }

    protected override IComponentContext CreateContainer(ContainerBuilder containerBuilder)
    {
        return containerBuilder.Build();
    }

    protected override ServiceResolver CreateAdapter(IComponentContext container)
    {
        return new ServiceResolver(container.ResolveOptional);
    }
}