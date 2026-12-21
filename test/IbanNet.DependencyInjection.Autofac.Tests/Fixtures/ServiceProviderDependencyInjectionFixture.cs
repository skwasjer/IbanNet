using Autofac;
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
        return new();
    }

    protected override void Configure(ContainerBuilder containerBuilder, Action<IIbanNetOptionsBuilder> configurer)
    {
        containerBuilder.RegisterIbanNet(configurer, _preserveCurrentRegistry);
    }

    protected override IComponentContext CreateContainer(ContainerBuilder containerBuilder)
    {
        return containerBuilder.Build();
    }

    protected override DependencyResolverAdapter CreateAdapter(IComponentContext container)
    {
        return new AutofacDependencyResolverAdapter(container);
    }
}