using IbanNet.DependencyInjection.Autofac.Fixtures;

namespace IbanNet.DependencyInjection.Autofac.Specs;

public class ShouldPreserveCurrentRegistrySpec : TestHelpers.Specs.ShouldPreserveCurrentRegistrySpec
{
    public ShouldPreserveCurrentRegistrySpec() : base(new AutofacDependencyInjectionFixture(true))
    {
    }
}