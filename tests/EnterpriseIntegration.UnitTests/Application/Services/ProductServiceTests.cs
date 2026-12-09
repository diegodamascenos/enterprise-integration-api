using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.DTOs.Products;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Services;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Exceptions;
using Moq;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Services;

public sealed class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _repository = new Mock<IProductRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();

        _service = new ProductService(
            _repository.Object,
            _unitOfWork.Object);
    }

    private static Product CreateProduct()
    {
        return new Product(
            "PRD-001",
            "Test Product",
            150.00m);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldCreateProduct()
    {
        var request = new CreateProductRequest(
            "PRD-001",
            "Test Product",
            150.00m);

        _repository
            .Setup(repository => repository.ExistsByExternalIdAsync(
                request.ExternalId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _service.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.ExternalId, result.ExternalId);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Price, result.Price);
        Assert.True(result.IsActive);

        _repository.Verify(repository => repository.AddAsync(
            It.Is<Product>(product =>
                product.ExternalId == request.ExternalId &&
                product.Name == request.Name &&
                product.Price == request.Price),
            It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateExternalId_ShouldThrowConflictException()
    {
        var request = new CreateProductRequest(
            "PRD-001",
            "Test Product",
            150.00m);

        _repository
            .Setup(repository => repository.ExistsByExternalIdAsync(
                request.ExternalId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(request));

        _repository.Verify(repository => repository.AddAsync(
            It.IsAny<Product>(),
            It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithNegativePrice_ShouldThrowDomainException()
    {
        var request = new CreateProductRequest(
            "PRD-001",
            "Test Product",
            -10.00m);

        await Assert.ThrowsAsync<DomainException>(
            () => _service.CreateAsync(request));

        _repository.Verify(repository => repository.AddAsync(
            It.IsAny<Product>(),
            It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithZeroPrice_ShouldCreateProduct()
    {
        var request = new CreateProductRequest(
            "PRD-001",
            "Free Product",
            0m);

        var result = await _service.CreateAsync(request);

        Assert.Equal(0m, result.Price);
        Assert.True(result.IsActive);

        _repository.Verify(repository => repository.AddAsync(
            It.IsAny<Product>(),
            It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingProduct_ShouldReturnProduct()
    {
        var product = CreateProduct();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.GetByIdAsync(product.Id);

        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Price, result.Price);
    }

    [Fact]
    public async Task GetByIdAsync_WithMissingProduct_ShouldThrowNotFoundException()
    {
        var id = Guid.NewGuid();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(id));
    }

    [Fact]
    public async Task GetByIdAsync_WithEmptyId_ShouldThrowValidationException()
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.GetByIdAsync(Guid.Empty));

        _repository.Verify(repository => repository.GetByIdAsync(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByExternalIdAsync_WithExistingProduct_ShouldReturnProduct()
    {
        var product = CreateProduct();

        _repository
            .Setup(repository => repository.GetByExternalIdAsync(
                product.ExternalId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.GetByExternalIdAsync(
            product.ExternalId);

        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.ExternalId, result.ExternalId);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        var products = new List<Product>
        {
            CreateProduct(),
            new Product(
                "PRD-002",
                "Second Product",
                250.00m)
        };

        _repository
            .Setup(repository => repository.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("PRD-001", result[0].ExternalId);
        Assert.Equal("PRD-002", result[1].ExternalId);
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_ShouldUpdateProduct()
    {
        var product = CreateProduct();

        var request = new UpdateProductRequest(
            "Updated Product",
            200.00m);

        _repository
            .Setup(repository => repository.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.UpdateAsync(
            product.Id,
            request);

        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Price, result.Price);
        Assert.NotNull(result.UpdatedAt);

        _repository.Verify(repository => repository.Update(product),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNegativePrice_ShouldNotPersistChanges()
    {
        var product = CreateProduct();

        var originalName = product.Name;
        var originalPrice = product.Price;

        var request = new UpdateProductRequest(
            "Invalid Product",
            -50.00m);

        _repository
            .Setup(repository => repository.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        await Assert.ThrowsAsync<DomainException>(
            () => _service.UpdateAsync(product.Id, request));

        Assert.Equal(originalName, product.Name);
        Assert.Equal(originalPrice, product.Price);

        _repository.Verify(repository => repository.Update(
            It.IsAny<Product>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ActivateAsync_WithInactiveProduct_ShouldActivateProduct()
    {
        var product = CreateProduct();

        product.Deactivate();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        await _service.ActivateAsync(product.Id);

        Assert.True(product.IsActive);

        _repository.Verify(repository => repository.Update(product),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_WithActiveProduct_ShouldDeactivateProduct()
    {
        var product = CreateProduct();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        await _service.DeactivateAsync(product.Id);

        Assert.False(product.IsActive);

        _repository.Verify(repository => repository.Update(product),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_WithAlreadyActiveProduct_ShouldNotPersistChanges()
    {
        var product = CreateProduct();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        await _service.ActivateAsync(product.Id);

        Assert.True(product.IsActive);

        _repository.Verify(repository => repository.Update(
            It.IsAny<Product>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeactivateAsync_WithAlreadyInactiveProduct_ShouldNotPersistChanges()
    {
        var product = CreateProduct();

        product.Deactivate();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        await _service.DeactivateAsync(product.Id);

        Assert.False(product.IsActive);

        _repository.Verify(repository => repository.Update(
            It.IsAny<Product>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
