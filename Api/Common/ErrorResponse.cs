namespace Api.Common;

public sealed class ErrorResponse
{
    public string Message { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }

    public static ErrorResponse NotFound()
    {
        return new ErrorResponse { Message = "Data tidak ditemukan." };
    }

    public static ErrorResponse Validation(IReadOnlyDictionary<string, string[]> errors)
    {
        return new ErrorResponse
        {
            Message = "Data yang diberikan tidak valid.",
            Errors = errors,
        };
    }
}
