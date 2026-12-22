using System.Reflection;
using IbanNet.Registry;

#pragma warning disable CS0618 // The tests intentionally exercise the obsolete compatibility API.

namespace IbanNet;

public class IbanValidatorOptionsTests
{
    private readonly IbanValidatorOptions _sut;

    public IbanValidatorOptionsTests()
    {
        _sut = new IbanValidatorOptions();
    }

    [Fact]
    public void Registry_should_default_to_default_registry()
    {
        _sut.Registry.Should().BeSameAs(IbanRegistry.Default);
    }

    [Fact]
    public void Rules_should_default_to_empty_list()
    {
        _sut.Rules.Should().BeEmpty();
    }

    [Fact]
    public void Legacy_options_apis_should_be_marked_obsolete()
    {
        // Act
        ObsoleteAttribute? optionsAttribute = typeof(IbanValidatorOptions).GetCustomAttribute<ObsoleteAttribute>();
        ObsoleteAttribute? constructorAttribute = typeof(IbanValidator).GetConstructor([typeof(IbanValidatorOptions)])!
            .GetCustomAttribute<ObsoleteAttribute>();
        ObsoleteAttribute? propertyAttribute = typeof(IbanValidator).GetProperty("Options")!
            .GetCustomAttribute<ObsoleteAttribute>();
        Type builderType = typeof(IbanValidatorOptions).Assembly.GetType("IbanNet.DependencyInjection.IIbanNetOptionsBuilder", true)!;
        Type builderExtensionsType = typeof(IbanValidatorOptions).Assembly.GetType("IbanNet.DependencyInjection.IbanNetOptionsBuilderExtensions", true)!;

        // Assert
        optionsAttribute.Should().NotBeNull();
        constructorAttribute.Should().NotBeNull();
        propertyAttribute.Should().NotBeNull();
        builderType.GetCustomAttribute<ObsoleteAttribute>().Should().NotBeNull();
        builderExtensionsType.GetCustomAttribute<ObsoleteAttribute>().Should().NotBeNull();
    }
}

#pragma warning restore CS0618