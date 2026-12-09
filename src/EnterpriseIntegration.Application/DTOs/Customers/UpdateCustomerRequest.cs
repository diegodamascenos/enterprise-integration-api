namespace EnterpriseIntegration.Application.DTOs.Customers;

public sealed record UpdateCustomerRequest(
    string Name,
    string Email);
