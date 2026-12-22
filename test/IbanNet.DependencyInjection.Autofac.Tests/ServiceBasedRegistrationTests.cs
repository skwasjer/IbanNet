using Autofac;
using IbanNet.Registry;
using IbanNet.Validation.Results;
using IbanNet.Validation.Rules;
using TestHelpers;

namespace IbanNet.DependencyInjection.Autofac;

[Collection(nameof(SetsCurrentRegistry))]
public sealed class ServiceBasedRegistrationTests : IDisposable
{
    private readonly IIbanRegistry _initialCurrentRegistry = IbanRegistry.Current;

    [Fact]
    public void When_no_providers_are_registered_it_should_use_the_default_registry()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry registry = container.Resolve<IIbanRegistry>();

        // Assert
        registry.Should().BeEquivalentTo(IbanRegistry.Default, options => options.WithStrictOrdering());
        container.Resolve<IIbanValidator>().Should()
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
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        using IContainer container = builder.Build();

        // Act
        object firstService = container.Resolve(serviceType);

        // Assert
        container.Resolve(serviceType).Should().BeSameAs(firstService);
    }

    [Theory]
    [InlineData(typeof(IIbanParser))]
    [InlineData(typeof(IIbanValidator))]
    [InlineData(typeof(IIbanGenerator))]
    public void When_services_are_registered_before_register_iban_net_it_should_keep_custom_services(Type serviceType)
    {
        var builder = new ContainerBuilder();
        object customService = Substitute.For([serviceType], []);
        builder.RegisterInstance(customService).As(serviceType);
        builder.RegisterIbanNet();
        using IContainer container = builder.Build();

        // Act
        object actualService = container.Resolve(serviceType);

        // Assert
        actualService.Should().BeSameAs(customService);
    }

#if USE_SPANS
    [Fact]
    public void When_span_parser_is_registered_before_register_iban_net_it_should_keep_the_custom_service()
    {
        IIbanSpanParser customService = new IbanParser(IbanRegistry.Default);
        var builder = new ContainerBuilder();
        builder.RegisterInstance(customService).As<IIbanSpanParser>();
        builder.RegisterIbanNet();
        using IContainer container = builder.Build();

        // Act
        IIbanSpanParser actualService = container.Resolve<IIbanSpanParser>();

        // Assert
        actualService.Should().BeSameAs(customService);
    }

    [Fact]
    public void When_default_parser_interfaces_are_resolved_it_should_return_the_same_instance()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        using IContainer container = builder.Build();

        // Act
        IIbanParser parser = container.Resolve<IIbanParser>();

        // Assert
        container.Resolve<IIbanSpanParser>().Should().BeSameAs(parser);
    }
#endif

    [Fact]
    public void When_provider_service_is_registered_it_should_use_only_registered_providers_and_set_current()
    {
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance(CreateProvider("XX")).As<IIbanRegistryProvider>();
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry registry = container.Resolve<IIbanRegistry>();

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
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance(firstProvider).As<IIbanRegistryProvider>();
        builder.RegisterInstance(secondProvider).As<IIbanRegistryProvider>();
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry registry = container.Resolve<IIbanRegistry>();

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
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance(firstServiceRule).As<IIbanValidationRule>();
        builder.RegisterInstance(secondServiceRule).As<IIbanValidationRule>();
        builder.RegisterInstance(firstServiceRule).As<IIbanValidationRule>();
        using IContainer container = builder.Build();
        IIbanValidator validator = container.Resolve<IIbanValidator>();

        // Act
        ValidationResult result = validator.Validate("NL91ABNA0417164300");

        // Assert
        result.IsValid.Should().BeTrue();
        executionOrder.Should().Equal("first", "second", "first");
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
        builder.RegisterInstance(CreateProvider("XX")).As<IIbanRegistryProvider>();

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
    public void When_current_registry_preservation_is_enabled_it_should_preserve_current_with_direct_registry()
    {
        IIbanRegistry previousRegistry = new IbanRegistry();
        IIbanRegistry customRegistry = new IbanRegistry();
        IbanRegistry.Current = previousRegistry;
        var builder = new ContainerBuilder();
        builder.RegisterInstance(customRegistry).As<IIbanRegistry>();
        builder.RegisterIbanNet(preserveCurrentRegistry: true);
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry actual = container.Resolve<IIbanRegistry>();

        // Assert
        actual.Should().BeSameAs(customRegistry);
        IbanRegistry.Current.Should().BeSameAs(previousRegistry);
    }

    [Fact]
    public void When_current_registry_preservation_is_enabled_it_should_preserve_current_with_provider_services()
    {
        IIbanRegistry previousRegistry = new IbanRegistry();
        IbanRegistry.Current = previousRegistry;
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet(preserveCurrentRegistry: true);
        builder.RegisterInstance(CreateProvider("XX")).As<IIbanRegistryProvider>();
        using IContainer container = builder.Build();

        // Act
        IIbanRegistry registry = container.Resolve<IIbanRegistry>();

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
