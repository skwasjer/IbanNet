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
        IIbanValidationRule serviceRule = CreateRule(executionOrder, "service");
        var builder = new ContainerBuilder();
        builder.RegisterIbanNet();
        builder.RegisterInstance(serviceRule).As<IIbanValidationRule>();
        builder.RegisterInstance(serviceRule).As<IIbanValidationRule>();
        using IContainer container = builder.Build();
        IIbanValidator validator = container.Resolve<IIbanValidator>();

        // Act
        ValidationResult result = validator.Validate("NL91ABNA0417164300");

        // Assert
        result.IsValid.Should().BeTrue();
        executionOrder.Should().Equal("service", "service");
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

#pragma warning restore CS0618
