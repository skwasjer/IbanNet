using IbanNet.DependencyInjection.Autofac.Fixtures;

namespace IbanNet.DependencyInjection.Autofac.Specs;

public class ShouldSetCurrentRegistrySpec : TestHelpers.Specs.ShouldSetCurrentRegistrySpec
{
    public ShouldSetCurrentRegistrySpec() : base(new AutofacDependencyInjectionFixture(false))
    {
    }
}