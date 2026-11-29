using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Api.Endpoints;

public static class ApiResults
{
    public static IResult NotFound()
    {
        return Results.Json(new { message = "Data tidak ditemukan." }, statusCode: StatusCodes.Status404NotFound);
    }

    public static IResult Validation(Dictionary<string, string[]> errors)
    {
        return Results.Json(
            new { message = "Data yang diberikan tidak valid.", errors },
            statusCode: StatusCodes.Status422UnprocessableEntity);
    }
}

public static class InputValidation
{
    public static Dictionary<string, string[]>? Validate(object input)
    {
        var results = new List<ValidationResult>();

        if (Validator.TryValidateObject(input, new ValidationContext(input), results, validateAllProperties: true))
        {
            return null;
        }

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        foreach (var result in results)
        {
            var members = result.MemberNames.Any() ? result.MemberNames : [string.Empty];
            var message = result.ErrorMessage ?? "Tidak valid.";

            foreach (var member in members)
            {
                var key = string.IsNullOrEmpty(member)
                    ? "request"
                    : JsonNamingPolicy.SnakeCaseLower.ConvertName(member);

                errors[key] = errors.TryGetValue(key, out var existing)
                    ? [.. existing, message]
                    : [message];
            }
        }

        return errors;
    }
}
