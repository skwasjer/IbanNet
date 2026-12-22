using Autofac;
using IbanNet.Registry;
using IbanNet.Validation.Results;
using IbanNet.Validation.Rules;
using TestHelpers;

#pragma warning disable CS0618 // The tests intentionally exercise the obsolete compatibility API.

namespace IbanNet.DependencyInjection.Autofac;

[Collection(nameof(SetsCurrentRegistry))]
public sealed class ServiceBasedRegistrationTests : IDisposable
{
    private readonly IIbanRegistry _initialCurrentRegistry = IbanRegistry.Current;

    [Fact]
    public void When_provider_service_is_registered_it_should_use_only_registered_providers_and_set_current()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance<IIbanRegistryProvider>(CreateProvider("XX"));
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry registry = container.Resolve<IIbanRegistry>();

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
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet(options => options.UseRegistryProvider(legacyProvider));
        builder.RegisterInstance(serviceProvider).As<IIbanRegistryProvider>();
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry registry = container.Resolve<IIbanRegistry>();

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
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet(options => options.WithRule(() => legacyRule));
        builder.RegisterInstance(serviceRule).As<IIbanValidationRule>();
        builder.RegisterInstance(serviceRule).As<IIbanValidationRule>();
        using IContainer container = builder.Build();
        IIbanValidator validator = container.Resolve<IIbanValidator>();

        // Act
        ValidationResult result = validator.Validate("NL91ABNA0417164300");

        // Assert
        result.IsValid.Should().BeTrue();
        executionOrder.Should().Equal("legacy", "service", "service");
    }

    [Fact]
    public void When_direct_registry_is_registered_before_register_iban_net_it_should_set_current()
    {
        IIbanRegistry registry = new IbanRegistry();
        var builder = new ContainerBuilder();
        builder.RegisterInstance(registry).As<IIbanRegistry>();
        builder.RegisterIbanNet();
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry actual = container.Resolve<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(registry);
        IbanRegistry.Current.Should().BeSameAs(registry);
    }

    [Fact]
    public void When_direct_registry_is_registered_after_register_iban_net_it_should_set_current()
    {
        IIbanRegistry registry = new IbanRegistry();
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance(registry).As<IIbanRegistry>();
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry actual = container.Resolve<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(registry);
        IbanRegistry.Current.Should().BeSameAs(registry);
    }

    [Fact]
    public void When_direct_registry_is_combined_with_provider_services_it_should_throw()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance<IIbanRegistry>(new IbanRegistry());
        builder.RegisterInstance<IIbanRegistryProvider>(CreateProvider("XX"));

        // Act
        Action act = () =>
        {
            using IContainer container = builder.Build();
            container.Resolve<IIbanRegistry>();
        };

        // Assert
        AssertConfigurationError(act, "directly registered IIbanRegistry cannot be combined");
    }

    [Fact]
    public void When_legacy_direct_registry_is_combined_with_provider_services_it_should_throw()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet(options => options.Configure(settings => settings.Registry = new IbanRegistry()));
        builder.RegisterInstance<IIbanRegistryProvider>(CreateProvider("XX"));

        // Act
        Action act = () =>
        {
            using IContainer container = builder.Build();
            container.Resolve<IIbanRegistry>();
        };

        // Assert
        AssertConfigurationError(act, "directly configured IIbanRegistry cannot be combined");
    }

    [Fact]
    public void When_legacy_default_registry_is_explicitly_configured_with_provider_services_it_should_throw()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet(options => options.Configure(settings => settings.Registry = IbanRegistry.Default));
        builder.RegisterInstance<IIbanRegistryProvider>(CreateProvider("XX"));

        // Act
        Action act = () =>
        {
            using IContainer container = builder.Build();
            container.Resolve<IIbanRegistry>();
        };

        // Assert
        AssertConfigurationError(act, "directly configured IIbanRegistry cannot be combined");
    }

    [Fact]
    public void When_multiple_direct_registries_are_registered_it_should_throw()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance<IIbanRegistry>(new IbanRegistry());
        builder.RegisterInstance<IIbanRegistry>(new IbanRegistry());

        // Act
        Action act = () =>
        {
            using IContainer container = builder.Build();
            container.Resolve<IIbanRegistry>();
        };

        // Assert
        AssertConfigurationError(act, "another direct registry");
    }

    [Fact]
    public void When_static_configuration_preservation_is_enabled_it_should_preserve_current_registry_and_validator()
    {
        IIbanRegistry previousRegistry = new IbanRegistry();
        IIbanRegistry customRegistry = new IbanRegistry();
        IIbanValidator previousValidator = Substitute.For<IIbanValidator>();
        IbanRegistry.Current = previousRegistry;
        Iban.Validator = previousValidator;
        var builder = new ContainerBuilder();
        builder.RegisterInstance(customRegistry).As<IIbanRegistry>();
        builder.RegisterIbanNet(preserveStaticValidator: true);
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry actual = container.Resolve<IIbanRegistry>();
        _ = container.Resolve<IIbanValidator>();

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

    private static void AssertConfigurationError(Action act, string expectedMessage)
    {
        Exception exception = act.Should().Throw<Exception>().Which;
        while (exception.InnerException is not null)
        {
            exception = exception.InnerException;
        }

        exception.Should().BeOfType<InvalidOperationException>()
            .Which.Message.Should().Contain(expectedMessage);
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
