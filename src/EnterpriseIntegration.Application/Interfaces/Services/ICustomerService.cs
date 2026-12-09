using EnterpriseIntegration.Application.DTOs.Customers;

namespace EnterpriseIntegration.Application.Interfaces.Services;

public interface ICustomerService
{
    Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> GetByExternalIdAsync(
        string externalId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CustomerResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> UpdateAsync(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
