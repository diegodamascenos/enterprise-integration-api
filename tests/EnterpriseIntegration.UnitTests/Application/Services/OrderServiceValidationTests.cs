using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.DTOs.Orders;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Services;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;
using Moq;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Services;

public sealed class OrderServiceValidationTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private readonly OrderService _service;
    private readonly Customer _customer;

    public OrderServiceValidationTests()
    {
        _service = new OrderService(
            _orderRepository.Object,
            _customerRepository.Object,
            _productRepository.Object,
            _unitOfWork.Object);

        _customer = new Customer(
            "CUS-001",
            "Test Customer",
            "customer@example.com");

        _customerRepository
            .Setup(r => r.GetByIdAsync(
                _customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(_customer);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task GetByExternalIdAsync_WithInvalidExternalId_ShouldThrowValidationException(
        string? externalId)
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.GetByExternalIdAsync(externalId!));

        _orderRepository.Verify(r => r.GetByExternalIdAsync(
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByExternalIdAsync_WithMissingOrder_ShouldThrowNotFoundException()
    {
        _orderRepository
            .Setup(r => r.GetByExternalIdAsync(
                "ORD-999",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByExternalIdAsync("ORD-999"));
    }

    [Fact]
    public async Task GetByCustomerIdAsync_WithEmptyId_ShouldThrowValidationException()
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.GetByCustomerIdAsync(Guid.Empty));

        _orderRepository.Verify(r => r.GetByCustomerIdAsync(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public async Task GetByStatusAsync_WithInvalidStatus_ShouldThrowValidationException(
        int status)
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.GetByStatusAsync((OrderStatus)status));

        _orderRepository.Verify(r => r.GetByStatusAsync(
            It.IsAny<OrderStatus>(),
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithNullRequest_ShouldThrowArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.CreateAsync(null!));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithNullItems_ShouldThrowValidationException()
    {
        var request = new CreateOrderRequest(
            "ORD-001",
            _customer.Id,
            null!);

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(request));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithNullItem_ShouldThrowValidationException()
    {
        var request = new CreateOrderRequest(
            "ORD-001",
            _customer.Id,
            new List<CreateOrderItemRequest>
            {
                null!
            });

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(request));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithEmptyProductId_ShouldThrowValidationException()
    {
        var request = new CreateOrderRequest(
            "ORD-001",
            _customer.Id,
            new List<CreateOrderItemRequest>
            {
                new(Guid.Empty, 1)
            });

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(request));

        _productRepository.Verify(r => r.GetByIdAsync(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()),
            Times.Never);

        VerifyNoPersistence();
    }

    [Fact]
    public async Task AddItemAsync_WithNullRequest_ShouldThrowArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.AddItemAsync(Guid.NewGuid(), null!));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task RemoveItemAsync_WithEmptyItemId_ShouldThrowValidationException()
    {
        var order = new Order("ORD-001", _customer.Id);

        _orderRepository
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.RemoveItemAsync(order.Id, Guid.Empty));

        VerifyNoPersistence();
    }

    private void VerifyNoPersistence()
    {
        _orderRepository.Verify(r => r.AddAsync(
            It.IsAny<Order>(),
            It.IsAny<CancellationToken>()),
            Times.Never);

        _orderRepository.Verify(r => r.Update(
            It.IsAny<Order>()),
            Times.Never);

        _unitOfWork.Verify(u => u.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
