using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.DTOs.Orders;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Services;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;
using EnterpriseIntegration.Domain.Exceptions;
using Moq;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Services;

public sealed class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<ICustomerRepository> _customerRepository = new();
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private readonly OrderService _service;
    private readonly Customer _customer;
    private readonly Product _product;

    public OrderServiceTests()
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

        _product = new Product(
            "PRD-001",
            "Test Product",
            150m);

        _customerRepository
            .Setup(r => r.GetByIdAsync(
                _customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(_customer);

        _productRepository
            .Setup(r => r.GetByIdAsync(
                _product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(_product);
    }

    private CreateOrderRequest CreateRequest()
    {
        return new CreateOrderRequest(
            "ORD-001",
            _customer.Id,
            new List<CreateOrderItemRequest>
            {
                new(_product.Id, 2)
            });
    }

    private Order CreateOrder(bool withItems = true)
    {
        var order = new Order("ORD-001", _customer.Id);

        if (withItems)
            order.AddItem(_product.Id, 2, _product.Price);

        _orderRepository
            .Setup(r => r.GetByIdAsync(
                order.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        return order;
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

    private void VerifyUpdate(Order order)
    {
        _orderRepository.Verify(
            r => r.Update(order),
            Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // Order creation

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldCreateOrder()
    {
        var result = await _service.CreateAsync(CreateRequest());

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("ORD-001", result.ExternalId);
        Assert.Equal(_customer.Id, result.CustomerId);
        Assert.Equal(OrderStatus.Pending, result.Status);
        Assert.Equal(300m, result.TotalAmount);
        Assert.Single(result.Items);

        _orderRepository.Verify(r => r.AddAsync(
            It.Is<Order>(o =>
                o.ExternalId == "ORD-001" &&
                o.TotalAmount == 300m),
            It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWork.Verify(u => u.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateExternalId_ShouldThrowConflictException()
    {
        _orderRepository
            .Setup(r => r.ExistsByExternalIdAsync(
                "ORD-001",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => _service.CreateAsync(CreateRequest()));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithEmptyItems_ShouldThrowValidationException()
    {
        var request = new CreateOrderRequest(
            "ORD-001",
            _customer.Id,
            Array.Empty<CreateOrderItemRequest>());

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(request));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithMissingCustomer_ShouldThrowNotFoundException()
    {
        _customerRepository
            .Setup(r => r.GetByIdAsync(
                _customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(CreateRequest()));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithInactiveCustomer_ShouldThrowBusinessRuleException()
    {
        _customer.Deactivate();

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.CreateAsync(CreateRequest()));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithMissingProduct_ShouldThrowNotFoundException()
    {
        _productRepository
            .Setup(r => r.GetByIdAsync(
                _product.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(CreateRequest()));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithInactiveProduct_ShouldThrowBusinessRuleException()
    {
        _product.Deactivate();

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.CreateAsync(CreateRequest()));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_WithInvalidQuantity_ShouldThrowDomainException()
    {
        var request = new CreateOrderRequest(
            "ORD-001",
            _customer.Id,
            new List<CreateOrderItemRequest>
            {
                new(_product.Id, 0)
            });

        await Assert.ThrowsAsync<DomainException>(
            () => _service.CreateAsync(request));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task CreateAsync_ShouldPreserveHistoricalProductPrice()
    {
        Order? persistedOrder = null;

        _orderRepository
            .Setup(r => r.AddAsync(
                It.IsAny<Order>(),
                It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>(
                (order, _) => persistedOrder = order)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(CreateRequest());

        _product.Update("Updated Product", 250m);

        Assert.NotNull(persistedOrder);
        Assert.Equal(150m, Assert.Single(persistedOrder.Items).UnitPrice);
        Assert.Equal(300m, persistedOrder.TotalAmount);
        Assert.Equal(150m, Assert.Single(result.Items).UnitPrice);
        Assert.Equal(300m, result.TotalAmount);
    }

    // Queries

    [Fact]
    public async Task GetByIdAsync_WithExistingOrder_ShouldReturnOrder()
    {
        var order = CreateOrder();

        var result = await _service.GetByIdAsync(order.Id);

        Assert.Equal(order.Id, result.Id);
        Assert.Equal(order.TotalAmount, result.TotalAmount);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetByIdAsync_WithMissingOrder_ShouldThrowNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByIdAsync_WithEmptyId_ShouldThrowValidationException()
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.GetByIdAsync(Guid.Empty));

        _orderRepository.Verify(r => r.GetByIdAsync(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByExternalIdAsync_ShouldReturnOrder()
    {
        var order = CreateOrder();

        _orderRepository
            .Setup(r => r.GetByExternalIdAsync(
                order.ExternalId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var result = await _service.GetByExternalIdAsync(
            order.ExternalId);

        Assert.Equal(order.Id, result.Id);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnOrders()
    {
        var order = CreateOrder();

        _orderRepository
            .Setup(r => r.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { order });

        var result = await _service.GetAllAsync();

        Assert.Equal(order.Id, Assert.Single(result).Id);
    }

    [Fact]
    public async Task GetByCustomerIdAsync_ShouldReturnCustomerOrders()
    {
        var order = CreateOrder();

        _orderRepository
            .Setup(r => r.GetByCustomerIdAsync(
                _customer.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { order });

        var result = await _service.GetByCustomerIdAsync(
            _customer.Id);

        Assert.Equal(
            _customer.Id,
            Assert.Single(result).CustomerId);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnMatchingOrders()
    {
        var order = CreateOrder();

        _orderRepository
            .Setup(r => r.GetByStatusAsync(
                OrderStatus.Pending,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Order> { order });

        var result = await _service.GetByStatusAsync(
            OrderStatus.Pending);

        Assert.Equal(
            OrderStatus.Pending,
            Assert.Single(result).Status);
    }

    // Order items

    [Fact]
    public async Task AddItemAsync_WithValidProduct_ShouldAddItem()
    {
        var order = CreateOrder(false);

        var result = await _service.AddItemAsync(
            order.Id,
            new AddOrderItemRequest(_product.Id, 3));

        Assert.Single(result.Items);
        Assert.Equal(450m, result.TotalAmount);

        VerifyUpdate(order);
    }

    [Fact]
    public async Task AddItemAsync_WithDuplicateProduct_ShouldThrowDomainException()
    {
        var order = CreateOrder();

        await Assert.ThrowsAsync<DomainException>(
            () => _service.AddItemAsync(
                order.Id,
                new AddOrderItemRequest(_product.Id, 1)));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task AddItemAsync_WithInactiveProduct_ShouldThrowBusinessRuleException()
    {
        var order = CreateOrder(false);

        _product.Deactivate();

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.AddItemAsync(
                order.Id,
                new AddOrderItemRequest(_product.Id, 1)));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task AddItemAsync_WithConfirmedOrder_ShouldThrowDomainException()
    {
        var order = CreateOrder();
        order.Confirm();

        var anotherProduct = new Product(
            "PRD-002",
            "Second Product",
            200m);

        _productRepository
            .Setup(r => r.GetByIdAsync(
                anotherProduct.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(anotherProduct);

        await Assert.ThrowsAsync<DomainException>(
            () => _service.AddItemAsync(
                order.Id,
                new AddOrderItemRequest(anotherProduct.Id, 1)));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task RemoveItemAsync_WithExistingItem_ShouldRemoveItem()
    {
        var order = CreateOrder();
        var itemId = order.Items.Single().Id;

        var result = await _service.RemoveItemAsync(
            order.Id,
            itemId);

        Assert.Empty(result.Items);
        Assert.Equal(0m, result.TotalAmount);

        VerifyUpdate(order);
    }

    [Fact]
    public async Task RemoveItemAsync_WithMissingItem_ShouldThrowDomainException()
    {
        var order = CreateOrder();

        await Assert.ThrowsAsync<DomainException>(
            () => _service.RemoveItemAsync(
                order.Id,
                Guid.NewGuid()));

        VerifyNoPersistence();
    }

    // Status transitions

    [Fact]
    public async Task ConfirmAsync_WithPendingOrder_ShouldConfirmOrder()
    {
        var order = CreateOrder();

        var result = await _service.ConfirmAsync(order.Id);

        Assert.Equal(OrderStatus.Confirmed, result.Status);

        VerifyUpdate(order);
    }

    [Fact]
    public async Task ConfirmAsync_WithEmptyOrder_ShouldThrowDomainException()
    {
        var order = CreateOrder(false);

        await Assert.ThrowsAsync<DomainException>(
            () => _service.ConfirmAsync(order.Id));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task StartProcessingAsync_ShouldSetProcessingStatus()
    {
        var order = CreateOrder();
        order.Confirm();

        var result = await _service.StartProcessingAsync(order.Id);

        Assert.Equal(OrderStatus.Processing, result.Status);

        VerifyUpdate(order);
    }

    [Fact]
    public async Task ShipAsync_ShouldSetShippedStatus()
    {
        var order = CreateOrder();
        order.Confirm();
        order.StartProcessing();

        var result = await _service.ShipAsync(order.Id);

        Assert.Equal(OrderStatus.Shipped, result.Status);

        VerifyUpdate(order);
    }

    [Fact]
    public async Task DeliverAsync_ShouldSetDeliveredStatus()
    {
        var order = CreateOrder();
        order.Confirm();
        order.StartProcessing();
        order.Ship();

        var result = await _service.DeliverAsync(order.Id);

        Assert.Equal(OrderStatus.Delivered, result.Status);

        VerifyUpdate(order);
    }

    [Fact]
    public async Task CancelAsync_WithPendingOrder_ShouldCancelOrder()
    {
        var order = CreateOrder();

        var result = await _service.CancelAsync(order.Id);

        Assert.Equal(OrderStatus.Cancelled, result.Status);

        VerifyUpdate(order);
    }

    [Fact]
    public async Task CancelAsync_WithShippedOrder_ShouldThrowDomainException()
    {
        var order = CreateOrder();
        order.Confirm();
        order.StartProcessing();
        order.Ship();

        await Assert.ThrowsAsync<DomainException>(
            () => _service.CancelAsync(order.Id));

        Assert.Equal(OrderStatus.Shipped, order.Status);

        VerifyNoPersistence();
    }
}
