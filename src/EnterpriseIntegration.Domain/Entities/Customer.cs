
using System.Net.Mail;
using EnterpriseIntegration.Domain.Common;
using EnterpriseIntegration.Domain.Exceptions;

namespace EnterpriseIntegration.Domain.Entities;

public sealed class Customer : BaseEntity
{
    public string ExternalId { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private Customer() { }

    public Customer(string externalId, string name, string email)
    {
        if (string.IsNullOrWhiteSpace(externalId))
            throw new DomainException("External ID is required.");

        ValidateCustomer(name, email);

        ExternalId = externalId.Trim();
        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();
        IsActive = true;
    }

    public void Update(string name, string email)
    {
        ValidateCustomer(name, email);

        Name = name.Trim();
        Email = email.Trim().ToLowerInvariant();

        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    private static void ValidateCustomer(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(email) ||
            !MailAddress.TryCreate(email.Trim(), out var address) ||
            !string.Equals(address.Address, email.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException("Invalid customer email.");
        }
    }
}
