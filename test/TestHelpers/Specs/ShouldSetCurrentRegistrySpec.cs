using IbanNet;
using IbanNet.DependencyInjection;
using IbanNet.Registry;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ShouldSetCurrentRegistrySpec : DiSpec
{
    private IIbanRegistry _initialRegistry = default!;
    private IIbanRegistry _configuredRegistry = default!;

    protected ShouldSetCurrentRegistrySpec(IDependencyInjectionFixture fixture) : base(fixture)
    {
    }

    protected override void Given()
    {
        IbanRegistry.Current = _initialRegistry = new IbanRegistry();
        _configuredRegistry = Substitute.For<IIbanRegistry>();
        Fixture.Configure(builder => builder.Configure(options => options.Registry = _configuredRegistry));
    }

    [Fact]
    public void When_resolving_registry_it_should_set_current_registry_to_the_configured_instance()
    {
        // Act
        IIbanRegistry? registry = Subject.GetService<IIbanRegistry>();

        // Assert
        registry.Should().BeSameAs(_configuredRegistry);
        IbanRegistry.Current.Should()
            .NotBeSameAs(_initialRegistry)
            .And.BeSameAs(registry);
    }

    [Fact]
    public void When_resolving_validator_it_should_set_legacy_validator_to_the_same_instance()
    {
        try
        {
            // Act
            IIbanValidator? validator = Subject.GetService<IIbanValidator>();

            // Assert
#pragma warning disable CS0618
            Iban.Validator.Should().BeSameAs(validator);
#pragma warning restore CS0618
        }
        finally
        {
#pragma warning disable CS0618
            Iban.Validator = null;
#pragma warning restore CS0618
        }
    }
}
