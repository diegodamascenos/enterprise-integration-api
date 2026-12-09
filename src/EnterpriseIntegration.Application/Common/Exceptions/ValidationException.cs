namespace EnterpriseIntegration.Application.Common.Exceptions;

public sealed class ValidationException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(
        IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public ValidationException(string propertyName, string message)
        : this(new Dictionary<string, string[]>
        {
            [propertyName] = new[] { message }
        })
    {
    }
}
