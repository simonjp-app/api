namespace Api.Shared;

public sealed class ServiceResult<T>
    where T : class
{
    private ServiceResult(T? value, Dictionary<string, string[]>? errors, bool notFound)
    {
        Value = value;
        Errors = errors;
        NotFound = notFound;
    }

    public T? Value { get; }

    public Dictionary<string, string[]>? Errors { get; }

    public bool NotFound { get; }

    public static ServiceResult<T> Ok(T value) => new(value, null, false);

    public static ServiceResult<T> Invalid(Dictionary<string, string[]> errors) => new(null, errors, false);

    public static ServiceResult<T> Missing() => new(null, null, true);
}
