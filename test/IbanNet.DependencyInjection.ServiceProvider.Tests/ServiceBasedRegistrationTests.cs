using IbanNet.Registry;
using IbanNet.Validation.Results;
using IbanNet.Validation.Rules;
using Microsoft.Extensions.DependencyInjection;
using TestHelpers;

#pragma warning disable CS0618 // The tests intentionally exercise the obsolete compatibility API.

namespace IbanNet.DependencyInjection.ServiceProvider;

[Collection(nameof(SetsCurrentRegistry))]
public sealed class ServiceBasedRegistrationTests : IDisposable
{
    private readonly IIbanRegistry _initialCurrentRegistry = IbanRegistry.Current;

    [Fact]
    public void When_provider_is_registered_after_add_iban_net_it_should_use_only_registered_providers_and_set_current()
    {
        IServiceCollection services = new ServiceCollection().AddIbanNet();
        services.AddSingleton<IIbanRegistryProvider>(CreateProvider("XX"));
        using var serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry registry = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        registry.TryGetValue("XX", out _).Should().BeTrue();
        registry.TryGetValue("NL", out _).Should().BeFalse();
        IbanRegistry.Current.Should().BeSameAs(registry);
    }

    [Fact]
    public void When_legacy_and_service_providers_are_registered_it_should_merge_them_in_order()
    {
        var legacyProvider = new TestRegistryProvider("XX");
        var serviceProvider = new TestRegistryProvider("XX", "YY");
        IServiceCollection services = new ServiceCollection().AddIbanNet(builder => builder.UseRegistryProvider(legacyProvider));
        services.AddSingleton<IIbanRegistryProvider>(serviceProvider);
        using var container = services.BuildServiceProvider();

        // Act
        IIbanRegistry registry = container.GetRequiredService<IIbanRegistry>();

        // Assert
        registry.TryGetValue("XX", out _).Should().BeTrue();
        registry.TryGetValue("YY", out _).Should().BeTrue();
        registry["XX"].Should().BeSameAs(legacyProvider.Single());
        registry.Providers.Should().ContainInOrder(legacyProvider, serviceProvider);
    }

    [Fact]
    public void When_legacy_rules_and_duplicate_service_rules_are_registered_it_should_preserve_order_and_duplicates()
    {
        var executionOrder = new List<string>();
        IIbanValidationRule legacyRule = CreateRule(executionOrder, "legacy");
        IIbanValidationRule serviceRule = CreateRule(executionOrder, "service");
        IServiceCollection services = new ServiceCollection()
            .AddIbanNet(builder => builder.WithRule(() => legacyRule));
        services.AddSingleton(serviceRule);
        services.AddSingleton(serviceRule);
        using var serviceProvider = services.BuildServiceProvider();
        IIbanValidator validator = serviceProvider.GetRequiredService<IIbanValidator>();

        // Act
        ValidationResult result = validator.Validate("NL91ABNA0417164300");

        // Assert
        result.IsValid.Should().BeTrue();
        executionOrder.Should().Equal("legacy", "service", "service");
    }

    [Fact]
    public void When_direct_registry_is_registered_before_add_iban_net_it_should_wrap_and_set_current()
    {
        IIbanRegistry registry = new IbanRegistry();
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton(registry);
        services.AddIbanNet();
        using var serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry actual = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(registry);
        IbanRegistry.Current.Should().BeSameAs(registry);
    }

    [Fact]
    public void When_direct_registry_is_combined_with_provider_services_it_should_throw()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<IIbanRegistry>(new IbanRegistry());
        services.AddIbanNet();
        services.AddSingleton<IIbanRegistryProvider>(CreateProvider("XX"));
        using var serviceProvider = services.BuildServiceProvider();

        // Act
        Action act = () => serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*directly registered IIbanRegistry cannot be combined*");
    }

    [Fact]
    public void When_legacy_direct_registry_is_combined_with_provider_services_it_should_throw()
    {
        IServiceCollection services = new ServiceCollection()
            .AddIbanNet(builder => builder.Configure(options => options.Registry = new IbanRegistry()));
        services.AddSingleton<IIbanRegistryProvider>(CreateProvider("XX"));
        using var serviceProvider = services.BuildServiceProvider();

        // Act
        Action act = () => serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*directly configured IIbanRegistry cannot be combined*");
    }

    [Fact]
    public void When_legacy_default_registry_is_explicitly_configured_with_provider_services_it_should_throw()
    {
        IServiceCollection services = new ServiceCollection()
            .AddIbanNet(builder => builder.Configure(options => options.Registry = IbanRegistry.Default));
        services.AddSingleton<IIbanRegistryProvider>(CreateProvider("XX"));
        using var serviceProvider = services.BuildServiceProvider();

        // Act
        Action act = () => serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*directly configured IIbanRegistry cannot be combined*");
    }

    [Fact]
    public void When_multiple_direct_registries_are_registered_before_add_iban_net_it_should_throw()
    {
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<IIbanRegistry>(new IbanRegistry());
        services.AddSingleton<IIbanRegistry>(new IbanRegistry());
        services.AddIbanNet();
        using var serviceProvider = services.BuildServiceProvider();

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
        using var serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry actual = serviceProvider.GetRequiredService<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(customRegistry);
        IbanRegistry.Current.Should().BeSameAs(previousRegistry);
    }

    [Fact]
    public void When_static_configuration_preservation_is_enabled_it_should_preserve_current_registry_and_validator()
    {
        IIbanRegistry previousRegistry = new IbanRegistry();
        IIbanRegistry customRegistry = new IbanRegistry();
        IIbanValidator previousValidator = Substitute.For<IIbanValidator>();
        IbanRegistry.Current = previousRegistry;
        Iban.Validator = previousValidator;
        IServiceCollection services = new ServiceCollection();
        services.AddSingleton<IIbanRegistry>(customRegistry);
        services.AddIbanNet(preserveStaticValidator: true);
        using var serviceProvider = services.BuildServiceProvider();

        // Act
        IIbanRegistry actual = serviceProvider.GetRequiredService<IIbanRegistry>();
        _ = serviceProvider.GetRequiredService<IIbanValidator>();

        // Assert
        actual.Should().BeSameAs(customRegistry);
        IbanRegistry.Current.Should().BeSameAs(previousRegistry);
        Iban.Validator.Should().BeSameAs(previousValidator);
    }

    public void Dispose()
    {
        Iban.Validator = null;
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

#pragma warning restore CS0618