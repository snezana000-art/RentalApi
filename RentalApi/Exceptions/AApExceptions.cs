namespace RentalApi.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

public class RequestValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public RequestValidationException(IDictionary<string, string[]> errors)
        : base("Ошибки валидации")
    {
        Errors = errors;
    }
}

public class ValidationErrors
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var list))
            _errors[field] = list = new List<string>();
        list.Add(message);
    }

    public void Required(string field, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            Add(field, $"Поле '{field}' обязательно для заполнения.");
    }

    public void ThrowIfAny()
    {
        if (_errors.Count > 0)
            throw new RequestValidationException(
                _errors.ToDictionary(e => e.Key, e => e.Value.ToArray()));
    }
}