using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.DTOs.Customers;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Interfaces.Services;
using EnterpriseIntegration.Application.Mappings;
using EnterpriseIntegration.Domain.Entities;

namespace EnterpriseIntegration.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(
        ICustomerRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var customer = new Customer(
            request.ExternalId,
            request.Name,
            request.Email);

        var exists = await _repository.ExistsByExternalIdAsync(
            customer.ExternalId,
            cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                $"Customer '{customer.ExternalId}' already exists.");
        }

        await _repository.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToResponse();
    }

    public async Task<CustomerResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var customer = await GetCustomerAsync(id, cancellationToken);

        return customer.ToResponse();
    }

    public async Task<CustomerResponse> GetByExternalIdAsync(
        string externalId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(externalId))
        {
            throw new ValidationException(
                nameof(externalId),
                "External ID is required.");
        }

        var customer = await _repository.GetByExternalIdAsync(
            externalId.Trim(),
            cancellationToken);

        if (customer is null)
            throw new NotFoundException(nameof(Customer), externalId);

        return customer.ToResponse();
    }

    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var customers = await _repository.GetAllAsync(cancellationToken);

        return customers
            .Select(customer => customer.ToResponse())
            .ToList();
    }

    public async Task<CustomerResponse> UpdateAsync(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var customer = await GetCustomerAsync(id, cancellationToken);

        customer.Update(request.Name, request.Email);

        _repository.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToResponse();
    }

    public async Task ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var customer = await GetCustomerAsync(id, cancellationToken);

        if (customer.IsActive)
            return;

        customer.Activate();

        _repository.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var customer = await GetCustomerAsync(id, cancellationToken);

        if (!customer.IsActive)
            return;

        customer.Deactivate();

        _repository.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Customer> GetCustomerAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationException(
                nameof(id),
                "Customer ID is required.");
        }

        var customer = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return customer
            ?? throw new NotFoundException(nameof(Customer), id);
    }
}
