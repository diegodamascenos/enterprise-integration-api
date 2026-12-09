using EnterpriseIntegration.Application.DTOs.Customers;
using EnterpriseIntegration.Domain.Entities;

namespace EnterpriseIntegration.Application.Mappings;

public static class CustomerMapping
{
    public static CustomerResponse ToResponse(this Customer customer)
    {
        return new CustomerResponse(
            customer.Id,
            customer.ExternalId,
            customer.Name,
            customer.Email,
            customer.IsActive,
            customer.CreatedAt,
            customer.UpdatedAt);
    }
}
