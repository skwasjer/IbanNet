using IbanNet;
using IbanNet.Registry;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ShouldUseDefaultRegistrySpec : DiSpec
{

    protected ShouldUseDefaultRegistrySpec(IDependencyInjectionFixture fixture)
        : base(fixture)
    {
    }

    protected override void Given()
    {
        Fixture.Configure(_ => { });
    }

    [Fact]
    public void Given_registry_is_not_configured_when_resolving_it_should_not_throw()
    {
        // Act & assert
        Func<IIbanValidator> act = () => Subject.GetRequiredService<IIbanValidator>();
        act.Should()
            .NotThrow("it should use default registry if none is set")
            .Which.Should()
            .NotBeNull()
            .And.Subject
            .Should()
            .BeOfType<IbanValidator>()
            .Which.Options.Registry.Should()
            .BeEquivalentTo(IbanRegistry.Default, opts => opts.WithStrictOrdering());
    }

}
