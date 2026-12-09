using EnterpriseIntegration.Application.Mappings;
using EnterpriseIntegration.Domain.Entities;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Mappings;

public sealed class CustomerMappingTests
{
    [Fact]
    public void ToResponse_ShouldMapAllProperties()
    {
        var customer = new Customer(
            "CUS-001",
            "Test Customer",
            "customer@example.com");

        var response = customer.ToResponse();

        Assert.Equal(customer.Id, response.Id);
        Assert.Equal(customer.ExternalId, response.ExternalId);
        Assert.Equal(customer.Name, response.Name);
        Assert.Equal(customer.Email, response.Email);
        Assert.Equal(customer.IsActive, response.IsActive);
        Assert.Equal(customer.CreatedAt, response.CreatedAt);
        Assert.Equal(customer.UpdatedAt, response.UpdatedAt);
    }

    [Fact]
    public void ToResponse_WithInactiveCustomer_ShouldPreserveStatus()
    {
        var customer = new Customer(
            "CUS-001",
            "Test Customer",
            "customer@example.com");

        customer.Deactivate();

        var response = customer.ToResponse();

        Assert.False(response.IsActive);
        Assert.NotNull(response.UpdatedAt);
        Assert.Equal(customer.UpdatedAt, response.UpdatedAt);
    }

    [Fact]
    public void ToResponse_WithUpdatedCustomer_ShouldMapCurrentValues()
    {
        var customer = new Customer(
            "CUS-001",
            "Original Name",
            "original@example.com");

        customer.Update(
            "Updated Name",
            "updated@example.com");

        var response = customer.ToResponse();

        Assert.Equal("Updated Name", response.Name);
        Assert.Equal("updated@example.com", response.Email);
        Assert.NotNull(response.UpdatedAt);
    }
}
