using IbanNet.DependencyInjection.ServiceProvider.Fixtures;

namespace IbanNet.DependencyInjection.ServiceProvider.Specs;

public class ShouldPreserveCurrentRegistrySpec : TestHelpers.Specs.ShouldPreserveCurrentRegistrySpec
{
    public ShouldPreserveCurrentRegistrySpec() : base(new ServiceProviderDependencyInjectionFixture(true))
    {
    }
}