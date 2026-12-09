using EnterpriseIntegration.Application.DTOs.Orders;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> GetByExternalIdAsync(
        string externalId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderResponse>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderResponse>> GetByStatusAsync(
        OrderStatus status,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> AddItemAsync(
        Guid orderId,
        AddOrderItemRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> RemoveItemAsync(
        Guid orderId,
        Guid itemId,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> ConfirmAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> StartProcessingAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> ShipAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> DeliverAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> CancelAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
