using IbanNet.Registry;
using IbanNet.Validation.Rules;

namespace TestHelpers.Fixtures;

public interface IDependencyInjectionFixture
{
    void AddRegistryProvider(IIbanRegistryProvider provider);

    void AddValidationRule(IIbanValidationRule rule);

    /// <summary>
    /// Builds the container and returns an adapter.
    /// </summary>
    ServiceResolver Build();
}