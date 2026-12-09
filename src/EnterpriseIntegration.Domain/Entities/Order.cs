
using EnterpriseIntegration.Domain.Common;
using EnterpriseIntegration.Domain.Enums;
using EnterpriseIntegration.Domain.Exceptions;

namespace EnterpriseIntegration.Domain.Entities;

public sealed class Order : BaseEntity
{
    private readonly List<OrderItem> _items = new();

    public string ExternalId { get; private set; } = string.Empty;
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderItem> Items =>
        _items.AsReadOnly();

    public decimal TotalAmount =>
        _items.Sum(item => item.TotalAmount);

    private Order() { }

    public Order(string externalId, Guid customerId)
    {
        if (string.IsNullOrWhiteSpace(externalId))
            throw new DomainException("External ID is required.");

        if (customerId == Guid.Empty)
            throw new DomainException("Customer ID is required.");

        ExternalId = externalId.Trim();
        CustomerId = customerId;
        Status = OrderStatus.Pending;
    }

    public void AddItem(
        Guid productId,
        int quantity,
        decimal unitPrice)
    {
        EnsurePending();

        if (_items.Any(item => item.ProductId == productId))
            throw new DomainException(
                "Product already exists in the order.");

        var item = new OrderItem(
            Id,
            productId,
            quantity,
            unitPrice);

        _items.Add(item);

        MarkAsUpdated();
    }

    public void RemoveItem(Guid itemId)
    {
        EnsurePending();

        var item = _items.FirstOrDefault(
            item => item.Id == itemId);

        if (item is null)
            throw new DomainException("Order item not found.");

        _items.Remove(item);

        MarkAsUpdated();
    }

    public void Confirm()
    {
        EnsurePending();

        if (_items.Count == 0)
            throw new DomainException(
                "An order must contain at least one item.");

        ChangeStatus(OrderStatus.Confirmed);
    }

    public void StartProcessing()
    {
        EnsureStatus(OrderStatus.Confirmed);
        ChangeStatus(OrderStatus.Processing);
    }

    public void Ship()
    {
        EnsureStatus(OrderStatus.Processing);
        ChangeStatus(OrderStatus.Shipped);
    }

    public void Deliver()
    {
        EnsureStatus(OrderStatus.Shipped);
        ChangeStatus(OrderStatus.Delivered);
    }

    public void Cancel()
    {
        if (Status is not (
            OrderStatus.Pending or
            OrderStatus.Confirmed or
            OrderStatus.Processing))
        {
            throw new DomainException(
                "Order cannot be cancelled in its current status.");
        }

        ChangeStatus(OrderStatus.Cancelled);
    }

    private void EnsurePending()
    {
        EnsureStatus(OrderStatus.Pending);
    }

    private void EnsureStatus(OrderStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new DomainException(
                $"Invalid order status. Expected: {expectedStatus}. " +
                $"Current: {Status}.");
        }
    }

    private void ChangeStatus(OrderStatus newStatus)
    {
        Status = newStatus;
        MarkAsUpdated();
    }
}
