using Autofac;

namespace IbanNet.DependencyInjection.Autofac;

public class AutofacRegistrationExtensionsTests
{
    [Fact]
    public void When_registering_without_arguments_it_should_return_container_builder()
    {
        var containerBuilder = new ContainerBuilder();

        // Act
        ContainerBuilder result = containerBuilder.RegisterIbanNet();

        // Assert
        result.Should().BeSameAs(containerBuilder);
    }

    [Fact]
    public void Given_null_argument_when_registering_it_should_throw()
    {
        ContainerBuilder? containerBuilder = null;

        // Act
        Func<ContainerBuilder> act = () => containerBuilder!.RegisterIbanNet();

        // Assert
        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName(nameof(containerBuilder));
    }

    [Fact]
    public void When_container_builder_is_null_and_current_registry_preservation_is_enabled_it_should_throw()
    {
        ContainerBuilder? containerBuilder = null;

        // Act
        Action act = () => containerBuilder!.RegisterIbanNet(preserveCurrentRegistry: true);

        // Assert
        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName(nameof(containerBuilder));
    }
}
