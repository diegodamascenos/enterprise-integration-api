
using EnterpriseIntegration.Domain.Common;
using EnterpriseIntegration.Domain.Exceptions;

namespace EnterpriseIntegration.Domain.Entities;

public sealed class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public decimal TotalAmount => Quantity * UnitPrice;

    private OrderItem() { }

    internal OrderItem(
        Guid orderId,
        Guid productId,
        int quantity,
        decimal unitPrice)
    {
        if (orderId == Guid.Empty)
            throw new DomainException("Order ID is required.");

        if (productId == Guid.Empty)
            throw new DomainException("Product ID is required.");

        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        if (unitPrice < 0)
            throw new DomainException("Unit price cannot be negative.");

        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }
}
