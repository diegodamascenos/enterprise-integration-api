using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Exceptions;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Domain;

public class ProductTests
{
    [Fact]
    public void Constructor_ShouldCreateValidProduct()
    {
        var product = new Product("PRD-001", "Notebook", 2500m);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("PRD-001", product.ExternalId);
        Assert.Equal("Notebook", product.Name);
        Assert.Equal(2500m, product.Price);
        Assert.True(product.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldRejectInvalidExternalId(string externalId)
    {
        Assert.Throws<DomainException>(() =>
            new Product(externalId, "Notebook", 2500m));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldRejectInvalidName(string name)
    {
        Assert.Throws<DomainException>(() =>
            new Product("PRD-001", name, 2500m));
    }

    [Fact]
    public void Constructor_ShouldRejectNegativePrice()
    {
        Assert.Throws<DomainException>(() =>
            new Product("PRD-001", "Notebook", -1m));
    }

    [Fact]
    public void Constructor_ShouldAcceptZeroPrice()
    {
        var product = new Product("PRD-001", "Sample", 0m);

        Assert.Equal(0m, product.Price);
    }

    [Fact]
    public void Update_ShouldChangeProductData()
    {
        var product = new Product("PRD-001", "Notebook", 2500m);

        product.Update("Notebook Pro", 3000m);

        Assert.Equal("Notebook Pro", product.Name);
        Assert.Equal(3000m, product.Price);
        Assert.NotNull(product.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldRejectNegativePrice()
    {
        var product = new Product("PRD-001", "Notebook", 2500m);

        Assert.Throws<DomainException>(() =>
            product.Update("Notebook Pro", -100m));

        Assert.Equal("Notebook", product.Name);
        Assert.Equal(2500m, product.Price);
    }

    [Fact]
    public void Deactivate_ShouldDisableProduct()
    {
        var product = new Product("PRD-001", "Notebook", 2500m);

        product.Deactivate();

        Assert.False(product.IsActive);
    }

    [Fact]
    public void Activate_ShouldEnableProduct()
    {
        var product = new Product("PRD-001", "Notebook", 2500m);

        product.Deactivate();
        product.Activate();

        Assert.True(product.IsActive);
    }
}
