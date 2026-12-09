using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.DTOs.Orders;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Interfaces.Services;
using EnterpriseIntegration.Application.Mappings;
using EnterpriseIntegration.Domain.Entities;
using EnterpriseIntegration.Domain.Enums;

namespace EnterpriseIntegration.Application.Services;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> CreateAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new ValidationException(
                nameof(request.Items),
                "At least one order item is required.");
        }

        var order = new Order(
            request.ExternalId,
            request.CustomerId);

        var exists = await _orderRepository.ExistsByExternalIdAsync(
            order.ExternalId,
            cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                $"Order '{order.ExternalId}' already exists.");
        }

        await GetActiveCustomerAsync(
            request.CustomerId,
            cancellationToken);

        foreach (var item in request.Items)
        {
            if (item is null)
            {
                throw new ValidationException(
                    nameof(request.Items),
                    "Order items cannot be null.");
            }

            var product = await GetActiveProductAsync(
                item.ProductId,
                cancellationToken);

            order.AddItem(
                product.Id,
                item.Quantity,
                product.Price);
        }

        await _orderRepository.AddAsync(
            order,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return order.ToResponse();
    }

    public async Task<OrderResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var order = await GetOrderAsync(
            id,
            cancellationToken);

        return order.ToResponse();
    }

    public async Task<OrderResponse> GetByExternalIdAsync(
        string externalId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(externalId))
        {
            throw new ValidationException(
                nameof(externalId),
                "External ID is required.");
        }

        var order = await _orderRepository.GetByExternalIdAsync(
            externalId.Trim(),
            cancellationToken);

        if (order is null)
        {
            throw new NotFoundException(
                nameof(Order),
                externalId);
        }

        return order.ToResponse();
    }

    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var orders = await _orderRepository.GetAllAsync(
            cancellationToken);

        return orders
            .Select(order => order.ToResponse())
            .ToList();
    }

    public async Task<IReadOnlyList<OrderResponse>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        if (customerId == Guid.Empty)
        {
            throw new ValidationException(
                nameof(customerId),
                "Customer ID is required.");
        }

        var orders = await _orderRepository.GetByCustomerIdAsync(
            customerId,
            cancellationToken);

        return orders
            .Select(order => order.ToResponse())
            .ToList();
    }

    public async Task<IReadOnlyList<OrderResponse>> GetByStatusAsync(
        OrderStatus status,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(status))
        {
            throw new ValidationException(
                nameof(status),
                "Invalid order status.");
        }

        var orders = await _orderRepository.GetByStatusAsync(
            status,
            cancellationToken);

        return orders
            .Select(order => order.ToResponse())
            .ToList();
    }

    public async Task<OrderResponse> AddItemAsync(
        Guid orderId,
        AddOrderItemRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var order = await GetOrderAsync(
            orderId,
            cancellationToken);

        var product = await GetActiveProductAsync(
            request.ProductId,
            cancellationToken);

        order.AddItem(
            product.Id,
            request.Quantity,
            product.Price);

        return await SaveOrderAsync(
            order,
            cancellationToken);
    }

    public async Task<OrderResponse> RemoveItemAsync(
        Guid orderId,
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        if (itemId == Guid.Empty)
        {
            throw new ValidationException(
                nameof(itemId),
                "Order item ID is required.");
        }

        var order = await GetOrderAsync(
            orderId,
            cancellationToken);

        order.RemoveItem(itemId);

        return await SaveOrderAsync(
            order,
            cancellationToken);
    }

    public Task<OrderResponse> ConfirmAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return ChangeStatusAsync(
            id,
            order => order.Confirm(),
            cancellationToken);
    }

    public Task<OrderResponse> StartProcessingAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return ChangeStatusAsync(
            id,
            order => order.StartProcessing(),
            cancellationToken);
    }

    public Task<OrderResponse> ShipAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return ChangeStatusAsync(
            id,
            order => order.Ship(),
            cancellationToken);
    }

    public Task<OrderResponse> DeliverAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return ChangeStatusAsync(
            id,
            order => order.Deliver(),
            cancellationToken);
    }

    public Task<OrderResponse> CancelAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return ChangeStatusAsync(
            id,
            order => order.Cancel(),
            cancellationToken);
    }

    private async Task<OrderResponse> ChangeStatusAsync(
        Guid id,
        Action<Order> changeStatus,
        CancellationToken cancellationToken)
    {
        var order = await GetOrderAsync(
            id,
            cancellationToken);

        changeStatus(order);

        return await SaveOrderAsync(
            order,
            cancellationToken);
    }

    private async Task<OrderResponse> SaveOrderAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        _orderRepository.Update(order);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return order.ToResponse();
    }

    private async Task<Order> GetOrderAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationException(
                nameof(id),
                "Order ID is required.");
        }

        var order = await _orderRepository.GetByIdAsync(
            id,
            cancellationToken);

        return order
            ?? throw new NotFoundException(nameof(Order), id);
    }

    private async Task<Customer> GetActiveCustomerAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationException(
                nameof(id),
                "Customer ID is required.");
        }

        var customer = await _customerRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (customer is null)
        {
            throw new NotFoundException(
                nameof(Customer),
                id);
        }

        if (!customer.IsActive)
        {
            throw new BusinessRuleException(
                $"Customer '{id}' is inactive.");
        }

        return customer;
    }

    private async Task<Product> GetActiveProductAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            throw new ValidationException(
                nameof(id),
                "Product ID is required.");
        }

        var product = await _productRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (product is null)
        {
            throw new NotFoundException(
                nameof(Product),
                id);
        }

        if (!product.IsActive)
        {
            throw new BusinessRuleException(
                $"Product '{id}' is inactive.");
        }

        return product;
    }
}
