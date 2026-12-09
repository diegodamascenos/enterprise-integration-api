using EnterpriseIntegration.Application.Interfaces.Services;
using EnterpriseIntegration.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseIntegration.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();

        services.AddScoped<IProductService, ProductService>();

        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
