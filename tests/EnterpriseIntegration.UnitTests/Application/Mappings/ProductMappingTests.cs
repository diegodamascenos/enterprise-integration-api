using EnterpriseIntegration.Application.Mappings;
using EnterpriseIntegration.Domain.Entities;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Mappings;

public sealed class ProductMappingTests
{
    [Fact]
    public void ToResponse_ShouldMapAllProperties()
    {
        var product = new Product(
            "PRD-001",
            "Test Product",
            150m);

        var response = product.ToResponse();

        Assert.Equal(product.Id, response.Id);
        Assert.Equal(product.ExternalId, response.ExternalId);
        Assert.Equal(product.Name, response.Name);
        Assert.Equal(product.Price, response.Price);
        Assert.Equal(product.IsActive, response.IsActive);
        Assert.Equal(product.CreatedAt, response.CreatedAt);
        Assert.Equal(product.UpdatedAt, response.UpdatedAt);
    }

    [Fact]
    public void ToResponse_WithInactiveProduct_ShouldPreserveStatus()
    {
        var product = new Product(
            "PRD-001",
            "Test Product",
            150m);

        product.Deactivate();

        var response = product.ToResponse();

        Assert.False(response.IsActive);
        Assert.NotNull(response.UpdatedAt);
        Assert.Equal(product.UpdatedAt, response.UpdatedAt);
    }

    [Fact]
    public void ToResponse_WithUpdatedProduct_ShouldMapCurrentValues()
    {
        var product = new Product(
            "PRD-001",
            "Original Product",
            150m);

        product.Update("Updated Product", 250m);

        var response = product.ToResponse();

        Assert.Equal("Updated Product", response.Name);
        Assert.Equal(250m, response.Price);
        Assert.NotNull(response.UpdatedAt);
    }
}
