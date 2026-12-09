using EnterpriseIntegration.Application.Common.Exceptions;
using Xunit;

namespace EnterpriseIntegration.UnitTests.Application.Exceptions;

public sealed class ApplicationExceptionTests
{
    [Fact]
    public void NotFoundException_ShouldPreserveCustomMessage()
    {
        const string message = "Customer was not found.";

        var exception = new NotFoundException(message);

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public void NotFoundException_WithEntityAndKey_ShouldIncludeBoth()
    {
        var id = Guid.NewGuid();

        var exception = new NotFoundException("Customer", id);

        Assert.Contains("Customer", exception.Message);
        Assert.Contains(id.ToString(), exception.Message);
    }

    [Fact]
    public void ValidationException_ShouldPreserveMultipleErrors()
    {
        var errors = new Dictionary<string, string[]>
        {
            ["Name"] = new[] { "Name is required." },
            ["Email"] = new[] { "Email is invalid." }
        };

        var exception = new ValidationException(errors);

        Assert.Equal(2, exception.Errors.Count);
        Assert.Equal(errors["Name"], exception.Errors["Name"]);
        Assert.Equal(errors["Email"], exception.Errors["Email"]);
    }

    [Fact]
    public void ValidationException_WithSingleError_ShouldExposePropertyAndMessage()
    {
        var exception = new ValidationException(
            "ExternalId",
            "ExternalId is required.");

        Assert.Single(exception.Errors);

        Assert.Equal(
            "ExternalId is required.",
            Assert.Single(exception.Errors["ExternalId"]));
    }

    [Fact]
    public void ConflictException_ShouldPreserveMessage()
    {
        const string message = "Resource already exists.";

        var exception = new ConflictException(message);

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public void BusinessRuleException_ShouldPreserveMessage()
    {
        const string message = "Customer is inactive.";

        var exception = new BusinessRuleException(message);

        Assert.Equal(message, exception.Message);
    }
}
