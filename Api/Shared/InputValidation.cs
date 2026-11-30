using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Api.Shared;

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
