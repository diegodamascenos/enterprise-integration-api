using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;
using EnterpriseIntegration.Domain.Exceptions;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Domain;

public class OrderTests
{
    [Fact]
    public void Constructor_ShouldCreatePendingOrder()
    {
        var customerId = Guid.NewGuid();
        var order = new Order("ORD-001", customerId);

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal("ORD-001", order.ExternalId);
        Assert.Equal(customerId, order.CustomerId);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.TotalAmount);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_ShouldRejectInvalidExternalId(string externalId)
    {
        Assert.Throws<DomainException>(() =>
            new Order(externalId, Guid.NewGuid()));
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyCustomerId()
    {
        Assert.Throws<DomainException>(() =>
            new Order("ORD-001", Guid.Empty));
    }

    [Fact]
    public void AddItem_ShouldAddProductToOrder()
    {
        var order = CreateOrder();
        var productId = Guid.NewGuid();

        order.AddItem(productId, 2, 100m);

        var item = Assert.Single(order.Items);

        Assert.Equal(productId, item.ProductId);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(100m, item.UnitPrice);
        Assert.Equal(200m, item.TotalAmount);
        Assert.Equal(200m, order.TotalAmount);
    }

    [Fact]
    public void AddItem_ShouldCalculateTotalAmount()
    {
        var order = CreateOrder();

        order.AddItem(Guid.NewGuid(), 2, 100m);
        order.AddItem(Guid.NewGuid(), 3, 50m);

        Assert.Equal(350m, order.TotalAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void AddItem_ShouldRejectInvalidQuantity(int quantity)
    {
        var order = CreateOrder();

        Assert.Throws<DomainException>(() =>
            order.AddItem(Guid.NewGuid(), quantity, 100m));
    }

    [Fact]
    public void AddItem_ShouldRejectNegativePrice()
    {
        var order = CreateOrder();

        Assert.Throws<DomainException>(() =>
            order.AddItem(Guid.NewGuid(), 1, -100m));
    }

    [Fact]
    public void AddItem_ShouldRejectEmptyProductId()
    {
        var order = CreateOrder();

        Assert.Throws<DomainException>(() =>
            order.AddItem(Guid.Empty, 1, 100m));
    }

    [Fact]
    public void AddItem_ShouldRejectDuplicateProduct()
    {
        var order = CreateOrder();
        var productId = Guid.NewGuid();

        order.AddItem(productId, 1, 100m);

        Assert.Throws<DomainException>(() =>
            order.AddItem(productId, 2, 100m));
    }

    [Fact]
    public void RemoveItem_ShouldRemoveExistingItem()
    {
        var order = CreateOrderWithItem();
        var item = Assert.Single(order.Items);

        order.RemoveItem(item.Id);

        Assert.Empty(order.Items);
        Assert.Equal(0m, order.TotalAmount);
    }

    [Fact]
    public void RemoveItem_ShouldRejectUnknownItem()
    {
        var order = CreateOrderWithItem();

        Assert.Throws<DomainException>(() =>
            order.RemoveItem(Guid.NewGuid()));
    }

    [Fact]
    public void Confirm_ShouldRejectEmptyOrder()
    {
        var order = CreateOrder();

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    [Fact]
    public void Confirm_ShouldChangeStatus()
    {
        var order = CreateOrderWithItem();

        order.Confirm();

        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void AddItem_ShouldRejectConfirmedOrder()
    {
        var order = CreateOrderWithItem();
        order.Confirm();

        Assert.Throws<DomainException>(() =>
            order.AddItem(Guid.NewGuid(), 1, 100m));
    }

    [Fact]
    public void RemoveItem_ShouldRejectConfirmedOrder()
    {
        var order = CreateOrderWithItem();
        order.Confirm();

        var item = Assert.Single(order.Items);

        Assert.Throws<DomainException>(() =>
            order.RemoveItem(item.Id));
    }

    [Fact]
    public void StartProcessing_ShouldRejectPendingOrder()
    {
        var order = CreateOrderWithItem();

        Assert.Throws<DomainException>(() =>
            order.StartProcessing());
    }

    [Fact]
    public void Ship_ShouldRejectConfirmedOrder()
    {
        var order = CreateOrderWithItem();
        order.Confirm();

        Assert.Throws<DomainException>(() => order.Ship());
    }

    [Fact]
    public void Deliver_ShouldRejectProcessingOrder()
    {
        var order = CreateOrderWithItem();
        order.Confirm();
        order.StartProcessing();

        Assert.Throws<DomainException>(() => order.Deliver());
    }

    [Fact]
    public void Order_ShouldCompleteFullLifecycle()
    {
        var order = CreateOrderWithItem();

        order.Confirm();
        Assert.Equal(OrderStatus.Confirmed, order.Status);

        order.StartProcessing();
        Assert.Equal(OrderStatus.Processing, order.Status);

        order.Ship();
        Assert.Equal(OrderStatus.Shipped, order.Status);

        order.Deliver();
        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    public void Cancel_ShouldAcceptValidStatus(OrderStatus status)
    {
        var order = CreateOrderAtStatus(status);

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Theory]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    public void Cancel_ShouldRejectInvalidStatus(OrderStatus status)
    {
        var order = CreateOrderAtStatus(status);

        Assert.Throws<DomainException>(() => order.Cancel());
    }

    [Fact]
    public void Confirm_ShouldRejectCancelledOrder()
    {
        var order = CreateOrderWithItem();
        order.Cancel();

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    private static Order CreateOrder()
    {
        return new Order("ORD-001", Guid.NewGuid());
    }

    private static Order CreateOrderWithItem()
    {
        var order = CreateOrder();

        order.AddItem(Guid.NewGuid(), 2, 100m);

        return order;
    }

    private static Order CreateOrderAtStatus(OrderStatus status)
    {
        var order = CreateOrderWithItem();

        if (status == OrderStatus.Cancelled)
        {
            order.Cancel();
            return order;
        }

        if (status >= OrderStatus.Confirmed)
            order.Confirm();

        if (status >= OrderStatus.Processing)
            order.StartProcessing();

        if (status >= OrderStatus.Shipped)
            order.Ship();

        if (status >= OrderStatus.Delivered)
            order.Deliver();

        return order;
    }
}
