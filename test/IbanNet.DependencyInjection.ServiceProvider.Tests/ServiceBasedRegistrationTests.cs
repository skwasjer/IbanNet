using System.Diagnostics.CodeAnalysis;
using IbanNet.Registry;
using IbanNet.Validation.Results;
using IbanNet.Validation.Rules;
using Microsoft.Extensions.DependencyInjection;
using TestHelpers;
using MSServiceProvider = Microsoft.Extensions.DependencyInjection.ServiceProvider;

namespace IbanNet.DependencyInjection.ServiceProvider;

[Collection(nameof(SetsCurrentRegistry))]
public sealed class ServiceBasedRegistrationTests : IDisposable
{
    private readonly IIbanRegistry _initialCurrentRegistry = IbanRegistry.Current;

    [Fact]
    public void When_no_providers_are_registered_it_should_use_the_default_registry()
    {
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry registry = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        registry.Should().BeEquivalentTo(IbanRegistry.Default, options => options.WithStrictOrdering());
        serviceProvider.GetRequiredService<IIbanValidator>().Should()
            .BeOfType<IbanValidator>().Which.SupportedCountries
            .Should().BeEquivalentTo(IbanRegistry.Default, options => options.WithStrictOrdering());
    }

    [Theory]
    [InlineData(typeof(IIbanRegistry))]
    [InlineData(typeof(IIbanParser))]
#if USE_SPANS
    [InlineData(typeof(IIbanSpanParser))]
#endif
    [InlineData(typeof(IIbanValidator))]
    [InlineData(typeof(IIbanGenerator))]
    public void When_default_services_are_resolved_it_should_return_singletons(Type serviceType)
    {
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        object firstService = serviceProvider.GetService(serviceType)!;

        // Assert
        serviceProvider.GetService(serviceType).Should().BeSameAs(firstService);
    }

    [Theory]
    [InlineData(typeof(IIbanParser))]
    [InlineData(typeof(IIbanValidator))]
    [InlineData(typeof(IIbanGenerator))]
    public void When_services_are_registered_before_add_iban_net_it_should_keep_custom_services(Type serviceType)
    {
        IServiceCollection services = new ServiceCollection();
        object customService = Substitute.For([serviceType], []);
        services.AddSingleton(serviceType, customService);
        services.AddIbanNet();
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        object actualService = serviceProvider.GetService(serviceType)!;

        // Assert
        actualService.Should().BeSameAs(customService);
    }

#if USE_SPANS
    [Fact]
    public void When_span_parser_is_registered_before_add_iban_net_it_should_keep_the_custom_service()
    {
        IIbanSpanParser customService = new IbanParser(IbanRegistry.Default);
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton(customService);
        services.AddIbanNet();
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanSpanParser actualService = serviceProvider.GetRequiredService<IIbanSpanParser>();

        // Assert
        actualService.Should().BeSameAs(customService);
    }

    [Fact]
    public void When_default_parser_interfaces_are_resolved_it_should_return_the_same_instance()
    {
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanParser parser = serviceProvider.GetRequiredService<IIbanParser>();

        // Assert
        serviceProvider.GetRequiredService<IIbanSpanParser>().Should().BeSameAs(parser);
    }
#endif

    [Fact]
    public void When_provider_is_registered_after_add_iban_net_it_should_use_only_registered_providers_and_set_current()
    {
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        services.AddSingleton<IIbanRegistryProvider>(CreateProvider("XX"));
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry registry = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        registry.TryGetValue("XX", out _).Should().BeTrue();
        registry.TryGetValue("NL", out _).Should().BeFalse();
        IbanRegistry.Current.Should().BeSameAs(registry);
    }

    [Fact]
    public void When_multiple_providers_are_registered_it_should_use_registration_order()
    {
        var firstProvider = new TestRegistryProvider("XX");
        var secondProvider = new TestRegistryProvider("XX", "YY");
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        services.AddSingleton<IIbanRegistryProvider>(firstProvider);
        services.AddSingleton<IIbanRegistryProvider>(secondProvider);
        using MSServiceProvider container = services.BuildServiceProvider();

        // Act
        IIbanRegistry registry = container.GetRequiredService<IIbanRegistry>();

        // Assert
        registry.TryGetValue("XX", out _).Should().BeTrue();
        registry.TryGetValue("YY", out _).Should().BeTrue();
        registry["XX"].Should().BeSameAs(firstProvider.Single());
        registry.Providers.Should().ContainInOrder(firstProvider, secondProvider);
    }

    [Fact]
    public void When_duplicate_service_rules_are_registered_it_should_preserve_order_and_duplicates()
    {
        var executionOrder = new List<string>();
        IIbanValidationRule firstServiceRule = CreateRule(executionOrder, "first");
        IIbanValidationRule secondServiceRule = CreateRule(executionOrder, "second");
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        services.AddSingleton(firstServiceRule);
        services.AddSingleton(secondServiceRule);
        services.AddSingleton(firstServiceRule);
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();
        IIbanValidator validator = serviceProvider.GetRequiredService<IIbanValidator>();

        // Act
        ValidationResult result = validator.Validate("NL91ABNA0417164300");

        // Assert
        result.IsValid.Should().BeTrue();
        executionOrder.Should().Equal("first", "second", "first");
    }

    [Fact]
    public void When_direct_registry_is_registered_before_add_iban_net_it_should_wrap_and_set_current()
    {
        IIbanRegistry registry = new IbanRegistry();
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton(registry);
        services.AddIbanNet();
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry actual = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(registry);
        IbanRegistry.Current.Should().BeSameAs(registry);
    }

    [Fact]
    [SuppressMessage("ReSharper", "AccessToDisposedClosure")]
    public void When_direct_registry_is_combined_with_provider_services_it_should_throw()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<IIbanRegistry>(new IbanRegistry());
        services.AddIbanNet();
        services.AddSingleton<IIbanRegistryProvider>(CreateProvider("XX"));
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        Action act = () => serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*directly registered IIbanRegistry cannot be combined*");
    }


    [Fact]
    [SuppressMessage("ReSharper", "AccessToDisposedClosure")]
    public void When_multiple_direct_registries_are_registered_before_add_iban_net_it_should_throw()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<IIbanRegistry>(new IbanRegistry());
        services.AddSingleton<IIbanRegistry>(new IbanRegistry());
        services.AddIbanNet();
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        Action act = () => serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*another direct registry*");
    }

    [Fact]
    public void When_direct_registry_is_registered_after_add_iban_net_it_should_bypass_current_registry_assignment()
    {
        IIbanRegistry previousRegistry = new IbanRegistry();
        IIbanRegistry customRegistry = new IbanRegistry();
        IbanRegistry.Current = previousRegistry;
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        services.AddSingleton(customRegistry);
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry actual = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(customRegistry);
        IbanRegistry.Current.Should().BeSameAs(previousRegistry);
    }

    [Fact]
    public void When_current_registry_preservation_is_enabled_it_should_preserve_current_with_direct_registry()
    {
        IIbanRegistry previousRegistry = new IbanRegistry();
        IIbanRegistry customRegistry = new IbanRegistry();
        IbanRegistry.Current = previousRegistry;
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton(customRegistry);
        services.AddIbanNet(preserveCurrentRegistry: true);
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry actual = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(customRegistry);
        IbanRegistry.Current.Should().BeSameAs(previousRegistry);
    }

    [Fact]
    public void When_current_registry_preservation_is_enabled_it_should_preserve_current_with_provider_services()
    {
        IIbanRegistry previousRegistry = new IbanRegistry();
        IbanRegistry.Current = previousRegistry;
        IServiceCollection services = new ServiceCollection().AddIbanNet(preserveCurrentRegistry: true);
        services.AddSingleton<IIbanRegistryProvider>(CreateProvider("XX"));
        using MSServiceProvider serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry registry = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        registry.TryGetValue("XX", out _).Should().BeTrue();
        IbanRegistry.Current.Should().BeSameAs(previousRegistry);
    }

    public void Dispose()
    {
        IbanRegistry.Current = _initialCurrentRegistry;
    }

    private static TestRegistryProvider CreateProvider(string countryCode)
    {
        return new TestRegistryProvider(countryCode);
    }

    private static IIbanValidationRule CreateRule(List<string> executionOrder, string name)
    {
        IIbanValidationRule rule = Substitute.For<IIbanValidationRule>();
        rule.Validate(Arg.Any<ValidationRuleContext>())
            .Returns(_ =>
            {
                executionOrder.Add(name);
                return ValidationRuleResult.Success;
            });
        return rule;
    }
}
