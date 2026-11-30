namespace Api.Shared;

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
