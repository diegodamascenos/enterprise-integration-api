namespace EnterpriseIntegration.Application.DTOs.Customers;

public sealed record CustomerResponse(
    Guid Id,
    string ExternalId,
    string Name,
    string Email,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
