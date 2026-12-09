using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Exceptions;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Domain;

public class CustomerTests
{
    [Fact]
    public void Constructor_ShouldCreateValidCustomer()
    {
        var customer = new Customer(
            "CUS-001", "John Doe", "john@example.com");

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal("CUS-001", customer.ExternalId);
        Assert.Equal("John Doe", customer.Name);
        Assert.Equal("john@example.com", customer.Email);
        Assert.True(customer.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldRejectInvalidExternalId(string externalId)
    {
        Assert.Throws<DomainException>(() =>
            new Customer(externalId, "John Doe", "john@example.com"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldRejectInvalidName(string name)
    {
        Assert.Throws<DomainException>(() =>
            new Customer("CUS-001", name, "john@example.com"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("invalid-email")]
    [InlineData("john@")]
    public void Constructor_ShouldRejectInvalidEmail(string email)
    {
        Assert.Throws<DomainException>(() =>
            new Customer("CUS-001", "John Doe", email));
    }

    [Fact]
    public void Constructor_ShouldNormalizeFields()
    {
        var customer = new Customer(
            " CUS-001 ", " John Doe ", "JOHN@EXAMPLE.COM");

        Assert.Equal("CUS-001", customer.ExternalId);
        Assert.Equal("John Doe", customer.Name);
        Assert.Equal("john@example.com", customer.Email);
    }

    [Fact]
    public void Update_ShouldChangeCustomerData()
    {
        var customer = new Customer(
            "CUS-001", "John Doe", "john@example.com");

        customer.Update("Jane Doe", "jane@example.com");

        Assert.Equal("Jane Doe", customer.Name);
        Assert.Equal("jane@example.com", customer.Email);
        Assert.NotNull(customer.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldRejectInvalidEmail()
    {
        var customer = new Customer(
            "CUS-001", "John Doe", "john@example.com");

        Assert.Throws<DomainException>(() =>
            customer.Update("Jane Doe", "invalid-email"));

        Assert.Equal("John Doe", customer.Name);
        Assert.Equal("john@example.com", customer.Email);
    }

    [Fact]
    public void Deactivate_ShouldDisableCustomer()
    {
        var customer = new Customer(
            "CUS-001", "John Doe", "john@example.com");

        customer.Deactivate();

        Assert.False(customer.IsActive);
    }

    [Fact]
    public void Activate_ShouldEnableCustomer()
    {
        var customer = new Customer(
            "CUS-001", "John Doe", "john@example.com");

        customer.Deactivate();
        customer.Activate();

        Assert.True(customer.IsActive);
    }
}
