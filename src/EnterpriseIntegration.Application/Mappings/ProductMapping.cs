using EnterpriseIntegration.Application.DTOs.Products;
using EnterpriseIntegration.Domain.Entities;

namespace EnterpriseIntegration.Application.Mappings;

public static class ProductMapping
{
    public static ProductResponse ToResponse(this Product product)
    {
        return new ProductResponse(
            product.Id,
            product.ExternalId,
            product.Name,
            product.Price,
            product.IsActive,
            product.CreatedAt,
            product.UpdatedAt);
    }
}
