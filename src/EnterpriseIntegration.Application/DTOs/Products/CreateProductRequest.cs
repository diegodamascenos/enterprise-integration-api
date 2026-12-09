namespace EnterpriseIntegration.Application.DTOs.Products;

public sealed record CreateProductRequest(
    string ExternalId,
    string Name,
    decimal Price);
