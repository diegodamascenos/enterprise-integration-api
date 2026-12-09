using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Application.DTOs.Orders;

public sealed record OrderResponse(
    Guid Id,
    string ExternalId,
    Guid CustomerId,
    OrderStatus Status,
    decimal TotalAmount,
    IReadOnlyList<OrderItemResponse> Items,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
