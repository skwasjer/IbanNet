using IbanNet;
using IbanNet.Registry;
using TestHelpers;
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
        Fixture.AddRegistryProvider(new TestRegistryProvider("XX"));
    }

    [Fact]
    public void When_resolving_registry_it_should_preserve_current_registry()
    {
        // Act
        IIbanRegistry registry = Subject.GetRequiredService<IIbanRegistry>();

        // Assert
        IbanRegistry.Current.Should()
            .BeSameAs(_initialRegistry)
            .And.NotBeSameAs(registry);
    }
}
