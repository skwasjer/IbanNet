using IbanNet.DependencyInjection.ServiceProvider.Fixtures;

namespace IbanNet.DependencyInjection.ServiceProvider.Specs;

public class ShouldSetCurrentRegistrySpec : TestHelpers.Specs.ShouldSetCurrentRegistrySpec
{
    public ShouldSetCurrentRegistrySpec() : base(new ServiceProviderDependencyInjectionFixture(false))
    {
    }
}