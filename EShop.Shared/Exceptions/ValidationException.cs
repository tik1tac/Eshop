namespace EShop.Shared.Exceptions;

public class ValidationException: Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("Validation failed")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Validation failed")
    {
        Errors = errors;
    }

    public override string ToString()
    {
        var errorsText = string.Join("; ", Errors.Select(e => $"{e.Key}: {string.Join(", ", e.Value)}"));
        return $"{Message}. Errors: {errorsText}";
    }
}
