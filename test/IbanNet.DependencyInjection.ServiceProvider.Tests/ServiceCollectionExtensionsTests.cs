using Microsoft.Extensions.DependencyInjection;
using TestHelpers;

namespace IbanNet.DependencyInjection.ServiceProvider;

public class ServiceCollectionExtensionsTests
{
    public class NullArgumentTests
    {
        [Fact]
        public void When_services_is_null_it_should_throw()
        {
            // Act
            Action act = () => ServiceCollectionExtensions.AddIbanNet(null!);

            // Assert
            act.Should().Throw<ArgumentNullException>().WithParameterName("services");
        }

        [Fact]
        public void When_services_is_null_and_current_registry_preservation_is_enabled_it_should_throw()
        {
            // Act
            Action act = () => ServiceCollectionExtensions.AddIbanNet(null!, preserveCurrentRegistry: true);

            // Assert
            act.Should().Throw<ArgumentNullException>().WithParameterName("services");
        }
    }
}
