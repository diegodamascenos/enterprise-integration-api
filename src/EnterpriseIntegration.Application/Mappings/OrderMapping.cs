using EnterpriseIntegration.Application.DTOs.Orders;
using EnterpriseIntegration.Domain.Entities;

namespace EnterpriseIntegration.Application.Mappings;

public static class OrderMapping
{
    public static OrderItemResponse ToResponse(this OrderItem item)
    {
        return new OrderItemResponse(
            item.Id,
            item.ProductId,
            item.Quantity,
            item.UnitPrice,
            item.TotalAmount);
    }

    public static OrderResponse ToResponse(this Order order)
    {
        return new OrderResponse(
            order.Id,
            order.ExternalId,
            order.CustomerId,
            order.Status,
            order.TotalAmount,
            order.Items.Select(item => item.ToResponse()).ToList(),
            order.CreatedAt,
            order.UpdatedAt);
    }
}
