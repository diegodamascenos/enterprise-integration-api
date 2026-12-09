using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.DTOs.Products;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Interfaces.Services;
using EnterpriseIntegration.Application.Mappings;
using EnterpriseIntegration.Domain.Entities;

namespace EnterpriseIntegration.Application.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IProductRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = new Product(
            request.ExternalId,
            request.Name,
            request.Price);

        var exists = await _repository.ExistsByExternalIdAsync(
            product.ExternalId,
            cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                $"Product '{product.ExternalId}' already exists.");
        }

        await _repository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToResponse();
    }

    public async Task<ProductResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductAsync(id, cancellationToken);

        return product.ToResponse();
    }

    public async Task<ProductResponse> GetByExternalIdAsync(
        string externalId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(externalId))
        {
            throw new ValidationException(
                nameof(externalId),
                "External ID is required.");
        }

        var product = await _repository.GetByExternalIdAsync(
            externalId.Trim(),
            cancellationToken);

        if (product is null)
            throw new NotFoundException(nameof(Product), externalId);

        return product.ToResponse();
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);

        return products
            .Select(product => product.ToResponse())
            .ToList();
    }

    public async Task<ProductResponse> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = await GetProductAsync(id, cancellationToken);

        product.Update(request.Name, request.Price);

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product.ToResponse();
    }

    public async Task ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductAsync(id, cancellationToken);

        if (product.IsActive)
            return;

        product.Activate();

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductAsync(id, cancellationToken);

        if (!product.IsActive)
            return;

        product.Deactivate();

        _repository.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Product> GetProductAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationException(
                nameof(id),
                "Product ID is required.");
        }

        var product = await _repository.GetByIdAsync(
            id,
            cancellationToken);

        return product
            ?? throw new NotFoundException(nameof(Product), id);
    }
}
