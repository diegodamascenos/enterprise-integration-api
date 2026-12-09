using EnterpriseIntegration.Application;
using EnterpriseIntegration.Application.Interfaces.Services;
using EnterpriseIntegration.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application;

public sealed class DependencyInjectionTests
{
    [Theory]
    [InlineData(typeof(ICustomerService), typeof(CustomerService))]
    [InlineData(typeof(IProductService), typeof(ProductService))]
    [InlineData(typeof(IOrderService), typeof(OrderService))]
    public void AddApplication_ShouldRegisterScopedService(
        Type serviceType,
        Type implementationType)
    {
        var services = new ServiceCollection();

        services.AddApplication();

        var descriptor = Assert.Single(
            services, s => s.ServiceType == serviceType);

        Assert.Equal(
            implementationType,
            descriptor.ImplementationType);

        Assert.Equal(
            ServiceLifetime.Scoped,
            descriptor.Lifetime);
    }

    [Fact]
    public void AddApplication_ShouldReturnOriginalServiceCollection()
    {
        var services = new ServiceCollection();

        var result = services.AddApplication();

        Assert.Same(services, result);
    }
}
