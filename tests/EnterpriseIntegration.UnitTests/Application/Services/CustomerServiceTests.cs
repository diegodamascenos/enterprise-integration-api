using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.DTOs.Customers;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Services;
using EnterpriseIntegration.Domain.Entities;
using Moq;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Services;

public sealed class CustomerServiceTests
{
    private readonly Mock<ICustomerRepository> _repository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _repository = new Mock<ICustomerRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();

        _service = new CustomerService(
            _repository.Object,
            _unitOfWork.Object);
    }

    private static Customer CreateCustomer()
    {
        return new Customer(
            "CUS-001",
            "Test Customer",
            "customer@example.com");
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldCreateCustomer()
    {
        var request = new CreateCustomerRequest(
            "CUS-001",
            "Test Customer",
            "customer@example.com");

        _repository
            .Setup(repository => repository.ExistsByExternalIdAsync(
                request.ExternalId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _service.CreateAsync(request);

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(request.ExternalId, result.ExternalId);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Email, result.Email);
        Assert.True(result.IsActive);

        _repository.Verify(repository => repository.AddAsync(
            It.Is<Customer>(customer =>
                customer.ExternalId == request.ExternalId &&
                customer.Name == request.Name &&
                customer.Email == request.Email),
            It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateExternalId_ShouldThrowConflictException()
    {
        var request = new CreateCustomerRequest(
            "CUS-001",
            "Test Customer",
            "customer@example.com");

        _repository
            .Setup(repository => repository.ExistsByExternalIdAsync(
                request.ExternalId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(request));

        _repository.Verify(repository => repository.AddAsync(
            It.IsAny<Customer>(),
            It.IsAny<CancellationToken>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingCustomer_ShouldReturnCustomer()
    {
        var customer = CreateCustomer();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var result = await _service.GetByIdAsync(customer.Id);

        Assert.Equal(customer.Id, result.Id);
        Assert.Equal(customer.Name, result.Name);
        Assert.Equal(customer.Email, result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_WithMissingCustomer_ShouldThrowNotFoundException()
    {
        var id = Guid.NewGuid();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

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
    public async Task GetByExternalIdAsync_WithExistingCustomer_ShouldReturnCustomer()
    {
        var customer = CreateCustomer();

        _repository
            .Setup(repository => repository.GetByExternalIdAsync(
                customer.ExternalId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var result = await _service.GetByExternalIdAsync(
            customer.ExternalId);

        Assert.Equal(customer.Id, result.Id);
        Assert.Equal(customer.ExternalId, result.ExternalId);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllCustomers()
    {
        var customers = new List<Customer>
        {
            CreateCustomer(),
            new Customer(
                "CUS-002",
                "Second Customer",
                "second@example.com")
        };

        _repository
            .Setup(repository => repository.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customers);

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("CUS-001", result[0].ExternalId);
        Assert.Equal("CUS-002", result[1].ExternalId);
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_ShouldUpdateCustomer()
    {
        var customer = CreateCustomer();

        var request = new UpdateCustomerRequest(
            "Updated Customer",
            "updated@example.com");

        _repository
            .Setup(repository => repository.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var result = await _service.UpdateAsync(
            customer.Id,
            request);

        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Email, result.Email);
        Assert.NotNull(result.UpdatedAt);

        _repository.Verify(repository => repository.Update(customer),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_WithInactiveCustomer_ShouldActivateCustomer()
    {
        var customer = CreateCustomer();

        customer.Deactivate();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await _service.ActivateAsync(customer.Id);

        Assert.True(customer.IsActive);

        _repository.Verify(repository => repository.Update(customer),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_WithActiveCustomer_ShouldDeactivateCustomer()
    {
        var customer = CreateCustomer();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await _service.DeactivateAsync(customer.Id);

        Assert.False(customer.IsActive);

        _repository.Verify(repository => repository.Update(customer),
            Times.Once);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_WithAlreadyActiveCustomer_ShouldNotPersistChanges()
    {
        var customer = CreateCustomer();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await _service.ActivateAsync(customer.Id);

        Assert.True(customer.IsActive);

        _repository.Verify(repository => repository.Update(
            It.IsAny<Customer>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeactivateAsync_WithAlreadyInactiveCustomer_ShouldNotPersistChanges()
    {
        var customer = CreateCustomer();

        customer.Deactivate();

        _repository
            .Setup(repository => repository.GetByIdAsync(
                customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        await _service.DeactivateAsync(customer.Id);

        Assert.False(customer.IsActive);

        _repository.Verify(repository => repository.Update(
            It.IsAny<Customer>()),
            Times.Never);

        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
