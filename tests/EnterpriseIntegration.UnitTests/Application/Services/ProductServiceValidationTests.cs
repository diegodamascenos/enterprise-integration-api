using EnterpriseIntegration.Application.Common.Exceptions;
using EnterpriseIntegration.Application.Interfaces.Repositories;
using EnterpriseIntegration.Application.Services;
using EnterpriseIntegration.Domain.Entities;
using Moq;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Services;

public sealed class ProductServiceValidationTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ProductService _service;

    public ProductServiceValidationTests()
    {
        _service = new ProductService(
            _repository.Object,
            _unitOfWork.Object);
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

        _repository.Verify(r => r.GetByExternalIdAsync(
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByExternalIdAsync_WithMissingProduct_ShouldThrowNotFoundException()
    {
        _repository
            .Setup(r => r.GetByExternalIdAsync(
                "PRD-999",
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByExternalIdAsync("PRD-999"));
    }

    [Fact]
    public async Task CreateAsync_WithNullRequest_ShouldThrowArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.CreateAsync(null!));

        VerifyNoPersistence();
    }

    [Fact]
    public async Task UpdateAsync_WithNullRequest_ShouldThrowArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.UpdateAsync(Guid.NewGuid(), null!));

        VerifyNoPersistence();
    }

    private void VerifyNoPersistence()
    {
        _repository.Verify(r => r.AddAsync(
            It.IsAny<Product>(),
            It.IsAny<CancellationToken>()),
            Times.Never);

        _repository.Verify(r => r.Update(
            It.IsAny<Product>()),
            Times.Never);

        _unitOfWork.Verify(u => u.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
