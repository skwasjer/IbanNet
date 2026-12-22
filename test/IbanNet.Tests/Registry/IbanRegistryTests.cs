using System.Globalization;
using IbanNet.Registry.Swift;
using IbanNet.Registry.Wikipedia;
using TestHelpers;

namespace IbanNet.Registry;

[Collection(nameof(SetsCurrentRegistry))]
public class IbanRegistryTests
{
    private readonly IbanRegistry _sut = new() { Providers = { new SwiftRegistryProvider() } };

    [Fact]
    public void Setting_current_registry_to_null_should_restore_the_default_registry()
    {
        IIbanRegistry previousRegistry = IbanRegistry.Current;
        try
        {
            IbanRegistry.Current = new IbanRegistry();

            // Act
            IbanRegistry.Current = null;

            // Assert
            IbanRegistry.Current.Should().BeSameAs(IbanRegistry.Default);
        }
        finally
        {
            IbanRegistry.Current = previousRegistry;
        }
    }

    [Fact]
    public void When_definitions_are_loaded_should_contain_exactly_n_items()
    {
        _sut.Count.Should().Be(new SwiftRegistryProvider().Count);
    }

    [Theory]
    [InlineData("nl")]
    [InlineData("GB")]
    [InlineData("fR")]
    public void Given_mixed_case_countryCode_when_trying_to_get_it_should_return(string countryCode)
    {
        _sut.TryGetValue(countryCode, out IbanCountry? country).Should().BeTrue();
        country.Should().NotBeNull();
        country.TwoLetterISORegionName.Should().Be(countryCode.ToUpperInvariant());
    }

    [Fact]
    public void Given_that_registry_is_not_yet_hydrated_when_adding_provider_it_should_not_throw()
    {
        var sut = new IbanRegistry { Providers = { new SwiftRegistryProvider() } };

        // Act
        Action act = () => sut.Providers.Add(Substitute.For<IIbanRegistryProvider>());

        // Assert
        act.Should().NotThrow();
        sut.Providers.Count.Should().Be(2);
    }

    [Fact]
    public void When_creating_registry_with_providers_it_should_snapshot_provider_enumerable()
    {
        var providers = new List<IIbanRegistryProvider>
        {
            new IbanRegistryListProvider([new IbanCountry("NL")])
        };
        var sut = new IbanRegistry(providers);
        providers.Add(new IbanRegistryListProvider([new IbanCountry("XX")]));

        // Act
        int count = sut.Count;

        // Assert
        count.Should().Be(1);
        sut.Providers.Should().ContainSingle();
        sut.TryGetValue("XX", out _).Should().BeFalse();
    }

    [Fact]
    public void When_creating_registry_with_duplicate_country_codes_it_should_use_first_provider()
    {
        var firstCountry = new IbanCountry("XX");
        var secondCountry = new IbanCountry("XX");
        var sut = new IbanRegistry(
        [
            new IbanRegistryListProvider([firstCountry]),
            new IbanRegistryListProvider([secondCountry])
        ]);

        // Act
        IbanCountry actual = sut["XX"];

        // Assert
        actual.Should().BeSameAs(firstCountry);
    }

    [Fact]
    public void Given_that_registry_has_been_hydrated_when_adding_another_provider_it_should_throw()
    {
        var sut = new IbanRegistry { Providers = { new SwiftRegistryProvider() } };

        // Act
        sut.Count.Should().BeGreaterThan(0); // Hydrate
        Action act = () => sut.Providers.Add(Substitute.For<IIbanRegistryProvider>());

        // Assert
        act.Should()
            .Throw<NotSupportedException>()
            .WithMessage("Collection is read-only.");
        sut.Providers.Should().HaveCount(1);
    }

    [Fact]
    public void Given_that_registry_has_been_hydrated_when_adding_another_provider_to_the_list_reference_it_should_not_affect_the_provider_property()
    {
        var sut = new IbanRegistry { Providers = { new SwiftRegistryProvider() } };

        // Act
        IList<IIbanRegistryProvider> providerRef = sut.Providers;
        sut.Count.Should().BeGreaterThan(0); // Hydrate
        providerRef.Add(Substitute.For<IIbanRegistryProvider>());

        // Assert
        sut.Providers.Should().HaveCount(1);
    }

    [Fact]
    public void Registry_should_be_ordered_by_country_code()
    {
        var reg = new IbanRegistry { Providers = { new SwiftRegistryProvider() } };

        // Act
        var countryCodes = reg.Select(c => c.TwoLetterISORegionName).ToList();

        // Assert
        countryCodes.Should().BeInAscendingOrder();
    }

    [Fact]
    public void Registry_should_be_ordered_by_country_code_using_ordinal_comparison()
    {
        using var cultureScope = new CultureScope(CultureInfo.GetCultureInfo("en-US"), uiCulture: false);
        var reg = new IbanRegistry
        {
            Providers =
            {
                new IbanRegistryListProvider([
                    new IbanCountry("ZA"),
                    new IbanCountry("ÅA")
                ])
            }
        };

        // Act
        string[] countryCodes = [.. reg.Select(c => c.TwoLetterISORegionName)];

        // Assert
        countryCodes.Should().Equal("ZA", "ÅA");
    }

    [Theory]
    [InlineData("NL")]
    [InlineData("FR", "DE")]
    [InlineData("TG")]
    public void When_creating_registry_with_filter_it_should_apply_the_filter_when_loading_from_all_providers(params string[] countryCodes)
    {
        var providers = new List<IIbanRegistryProvider> { new SwiftRegistryProvider(), new WikipediaRegistryProvider() };
        Func<IbanCountry, bool> filterMock = Substitute.For<Func<IbanCountry, bool>>();
        filterMock
            .Invoke(Arg.Any<IbanCountry>())
            .Returns(ci =>
            {
                string cc = ci.Arg<IbanCountry>().TwoLetterISORegionName;
                return countryCodes.Contains(cc);
            });

        // Act
        var sut = new IbanRegistry(filterMock) { Providers = providers };

        // Assert
        sut.Should().HaveCount(countryCodes.Length, "all countries should have been filtered out, and only have " + string.Join(",", countryCodes));
        foreach (string expectedCountryCode in countryCodes)
        {
            IbanCountry expectedCountry = providers
                .SelectMany(p => p.Where(cc => cc.TwoLetterISORegionName == expectedCountryCode))
                .First();
            sut.TryGetValue(expectedCountryCode, out IbanCountry? resolvedCountry)
                .Should()
                .BeTrue();
            resolvedCountry.Should().BeSameAs(expectedCountry);
        }

        filterMock.ReceivedCalls().Should().HaveCount(providers.Sum(provider => provider.Count), "each country from all providers should have been tested");
    }

    [Fact]
    public void When_creating_registry_with_null_filter_it_should_throw()
    {
        Func<IbanCountry, bool>? filter = null;

        // Act
        Func<IbanRegistry> act = () => new IbanRegistry(filter!);

        // Assert
        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName(nameof(filter));
    }
}
