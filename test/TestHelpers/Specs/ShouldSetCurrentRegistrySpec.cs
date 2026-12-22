using IbanNet;
using IbanNet.Registry;
using TestHelpers;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ShouldSetCurrentRegistrySpec : DiSpec
{
    private IIbanRegistry _initialRegistry = default!;

    protected ShouldSetCurrentRegistrySpec(IDependencyInjectionFixture fixture) : base(fixture)
    {
    }

    protected override void Given()
    {
        IbanRegistry.Current = _initialRegistry = new IbanRegistry();
        Fixture.AddRegistryProvider(new TestRegistryProvider("XX"));
    }

    [Fact]
    public void When_resolving_registry_it_should_set_current_registry_to_the_resolved_instance()
    {
        // Act
        IIbanRegistry registry = Subject.GetRequiredService<IIbanRegistry>();

        // Assert
        registry.Should().NotBeSameAs(_initialRegistry);
        IbanRegistry.Current.Should()
            .NotBeSameAs(_initialRegistry)
            .And.BeSameAs(registry);
    }
}
