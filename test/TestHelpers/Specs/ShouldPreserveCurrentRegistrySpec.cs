using IbanNet;
using IbanNet.DependencyInjection;
using IbanNet.Registry;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ShouldPreserveCurrentRegistrySpec : DiSpec
{
    private IIbanRegistry _initialRegistry = default!;

    protected ShouldPreserveCurrentRegistrySpec(IDependencyInjectionFixture fixture) : base(fixture)
    {
    }

    protected override void Given()
    {
        IbanRegistry.Current = _initialRegistry = new IbanRegistry();
        IIbanRegistry configuredRegistry = Substitute.For<IIbanRegistry>();
        Fixture.Configure(builder => builder.Configure(options => options.Registry = configuredRegistry));
    }

    [Fact]
    public void When_resolving_registry_it_should_preserve_current_registry()
    {
        // Act
        IIbanRegistry? registry = Subject.GetService<IIbanRegistry>();

        // Assert
        IbanRegistry.Current.Should()
            .BeSameAs(_initialRegistry)
            .And.NotBeSameAs(registry);
    }
}
