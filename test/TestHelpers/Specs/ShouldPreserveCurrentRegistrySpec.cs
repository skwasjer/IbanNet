using IbanNet;
using IbanNet.DependencyInjection;
using IbanNet.Registry;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ShouldPreserveCurrentRegistrySpec : DiSpec
{
    private IIbanRegistry _initialRegistry = default!;
    private IIbanValidator _initialValidator = default!;

    protected ShouldPreserveCurrentRegistrySpec(IDependencyInjectionFixture fixture) : base(fixture)
    {
    }

    protected override void Given()
    {
        IbanRegistry.Current = _initialRegistry = new IbanRegistry();
        _initialValidator = Substitute.For<IIbanValidator>();
#pragma warning disable CS0618
        Iban.Validator = _initialValidator;
#pragma warning restore CS0618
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

    [Fact]
    public void When_resolving_validator_it_should_preserve_legacy_validator()
    {
        try
        {
            // Act
            Subject.GetService<IIbanValidator>();

            // Assert
#pragma warning disable CS0618
            Iban.Validator.Should().BeSameAs(_initialValidator);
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
