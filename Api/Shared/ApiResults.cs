using Microsoft.AspNetCore.Mvc;

namespace Api.Shared;

public static class ApiResults
{
    public static IActionResult NotFound()
    {
        return new ObjectResult(new { message = "Data tidak ditemukan." })
        {
            StatusCode = StatusCodes.Status404NotFound
        };
    }

    public static IActionResult Validation(Dictionary<string, string[]> errors)
    {
        return new ObjectResult(new { message = "Data yang diberikan tidak valid.", errors })
        {
            StatusCode = StatusCodes.Status422UnprocessableEntity
        };
    }
}
