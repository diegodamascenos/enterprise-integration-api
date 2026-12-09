using EnterpriseIntegration.Application.Mappings;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Mappings;

public sealed class OrderMappingTests
{
    [Fact]
    public void ToResponse_ShouldMapAllOrderProperties()
    {
        var order = new Order(
            "ORD-001",
            Guid.NewGuid());

        order.AddItem(Guid.NewGuid(), 2, 150m);

        var response = order.ToResponse();

        Assert.Equal(order.Id, response.Id);
        Assert.Equal(order.ExternalId, response.ExternalId);
        Assert.Equal(order.CustomerId, response.CustomerId);
        Assert.Equal(order.Status, response.Status);
        Assert.Equal(order.TotalAmount, response.TotalAmount);
        Assert.Equal(order.CreatedAt, response.CreatedAt);
        Assert.Equal(order.UpdatedAt, response.UpdatedAt);
        Assert.Equal(order.Items.Count, response.Items.Count);
    }

    [Fact]
    public void ToResponse_ShouldMapAllOrderItemProperties()
    {
        var order = new Order(
            "ORD-001",
            Guid.NewGuid());

        order.AddItem(Guid.NewGuid(), 3, 125m);

        var item = Assert.Single(order.Items);
        var response = item.ToResponse();

        Assert.Equal(item.Id, response.Id);
        Assert.Equal(item.ProductId, response.ProductId);
        Assert.Equal(item.Quantity, response.Quantity);
        Assert.Equal(item.UnitPrice, response.UnitPrice);
        Assert.Equal(item.TotalAmount, response.TotalAmount);
        Assert.Equal(375m, response.TotalAmount);
    }

    [Fact]
    public void ToResponse_WithMultipleItems_ShouldMapAllItems()
    {
        var order = new Order(
            "ORD-001",
            Guid.NewGuid());

        order.AddItem(Guid.NewGuid(), 2, 150m);
        order.AddItem(Guid.NewGuid(), 3, 100m);

        var response = order.ToResponse();

        Assert.Equal(2, response.Items.Count);
        Assert.Equal(600m, response.TotalAmount);
        Assert.Equal(300m, response.Items[0].TotalAmount);
        Assert.Equal(300m, response.Items[1].TotalAmount);
    }

    [Fact]
    public void ToResponse_WithEmptyOrder_ShouldReturnEmptyItems()
    {
        var order = new Order(
            "ORD-001",
            Guid.NewGuid());

        var response = order.ToResponse();

        Assert.Empty(response.Items);
        Assert.Equal(0m, response.TotalAmount);
        Assert.Equal(OrderStatus.Pending, response.Status);
    }

    [Fact]
    public void ToResponse_WithConfirmedOrder_ShouldPreserveStatus()
    {
        var order = new Order(
            "ORD-001",
            Guid.NewGuid());

        order.AddItem(Guid.NewGuid(), 1, 150m);
        order.Confirm();

        var response = order.ToResponse();

        Assert.Equal(OrderStatus.Confirmed, response.Status);
        Assert.NotNull(response.UpdatedAt);
    }

    [Fact]
    public void ToResponse_ShouldPreserveSnapshotAfterOrderChanges()
    {
        var order = new Order(
            "ORD-001",
            Guid.NewGuid());

        order.AddItem(Guid.NewGuid(), 2, 150m);

        var response = order.ToResponse();

        order.AddItem(Guid.NewGuid(), 1, 200m);

        Assert.Single(response.Items);
        Assert.Equal(300m, response.TotalAmount);
        Assert.Equal(500m, order.TotalAmount);
        Assert.Equal(2, order.Items.Count);
    }
}
