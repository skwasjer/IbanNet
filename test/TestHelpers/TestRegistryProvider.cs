using System.Collections;
using System.Linq;
using IbanNet.Registry;

namespace TestHelpers;

public sealed class TestRegistryProvider : IIbanRegistryProvider
{
    private readonly ICollection<IbanCountry> _countries;

    public TestRegistryProvider(params string[] countryCodes)
    {
        _countries = countryCodes.Select(countryCode => new IbanCountry(countryCode)).ToList();
    }

    public IEnumerator<IbanCountry> GetEnumerator()
    {
        return _countries.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public int Count => _countries.Count;
}