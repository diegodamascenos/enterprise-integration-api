namespace EnterpriseIntegration.Application.DTOs.Orders;

public sealed record CreateOrderRequest(
    string ExternalId,
    Guid CustomerId,
    IReadOnlyList<CreateOrderItemRequest> Items);
