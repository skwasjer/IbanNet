using IbanNet;
using IbanNet.Registry;
using TestHelpers;
using TestHelpers.Fixtures;

namespace TestHelpers.Specs;

public abstract class ConfiguredRegistrySpec : DiSpec
{
    protected ConfiguredRegistrySpec(IDependencyInjectionFixture fixture)
        : base(fixture)
    {
    }

    protected override void Given()
    {
        Fixture.AddRegistryProvider(new TestRegistryProvider("XX", "YY"));
    }

    [Theory]
    [InlineData("XX")]
    [InlineData("YY")]
    public void When_resolving_registered_country_it_should_be_available(string countryCode)
    {
        IIbanRegistry registry = Subject.GetRequiredService<IIbanRegistry>();
        registry[countryCode].TwoLetterISORegionName.Should().Be(countryCode);
    }

    [Fact]
    public void When_resolving_unregistered_country_it_should_throw()
    {
        IIbanRegistry registry = Subject.GetRequiredService<IIbanRegistry>();
        Action act = () => _ = registry["DE"];

        act.Should().Throw<KeyNotFoundException>();
    }
}