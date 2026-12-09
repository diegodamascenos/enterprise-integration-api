namespace EnterpriseIntegration.Application.DTOs.Products;

public sealed record ProductResponse(
    Guid Id,
    string ExternalId,
    string Name,
    decimal Price,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
