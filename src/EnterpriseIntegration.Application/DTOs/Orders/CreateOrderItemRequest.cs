namespace EnterpriseIntegration.Application.DTOs.Orders;

public sealed record CreateOrderItemRequest(
    Guid ProductId,
    int Quantity);
