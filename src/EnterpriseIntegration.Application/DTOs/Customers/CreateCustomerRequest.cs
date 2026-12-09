namespace EnterpriseIntegration.Application.DTOs.Customers;

public sealed record CreateCustomerRequest(
    string ExternalId,
    string Name,
    string Email);
