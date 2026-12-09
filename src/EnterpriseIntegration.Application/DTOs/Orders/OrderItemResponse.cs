namespace EnterpriseIntegration.Application.DTOs.Orders;

public sealed record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount);
