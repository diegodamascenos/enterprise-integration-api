
using EnterpriseIntegration.Domain.Common;
using EnterpriseIntegration.Domain.Exceptions;

namespace EnterpriseIntegration.Domain.Entities;

public sealed class Product : BaseEntity
{
    public string ExternalId { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }

    private Product() { }

    public Product(string externalId, string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(externalId))
            throw new DomainException("External ID is required.");

        ValidateProduct(name, price);

        ExternalId = externalId.Trim();
        Name = name.Trim();
        Price = price;
        IsActive = true;
    }

    public void Update(string name, decimal price)
    {
        ValidateProduct(name, price);

        Name = name.Trim();
        Price = price;

        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    private static void ValidateProduct(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name is required.");

        if (price < 0)
            throw new DomainException("Product price cannot be negative.");
    }
}
