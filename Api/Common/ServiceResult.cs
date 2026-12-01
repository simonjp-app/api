namespace Api.Common;

public enum ServiceStatus
{
    Ok,
    NotFound,
    Invalid,
}

public sealed class ServiceResult<TEntity>
{
    private ServiceResult(ServiceStatus status, TEntity? value, IReadOnlyDictionary<string, string[]>? errors)
    {
        Status = status;
        Value = value;
        Errors = errors;
    }

    public ServiceStatus Status { get; }
    public TEntity? Value { get; }
    public IReadOnlyDictionary<string, string[]>? Errors { get; }

    public static ServiceResult<TEntity> Ok(TEntity value)
    {
        return new ServiceResult<TEntity>(ServiceStatus.Ok, value, null);
    }

    public static ServiceResult<TEntity> NotFound()
    {
        return new ServiceResult<TEntity>(ServiceStatus.NotFound, default, null);
    }

    public static ServiceResult<TEntity> Invalid(string field, string message)
    {
        var errors = new Dictionary<string, string[]> { [field] = [message] };
        return new ServiceResult<TEntity>(ServiceStatus.Invalid, default, errors);
    }
}
