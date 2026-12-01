using System.Text.Json.Serialization;
using Api.Common;
using Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(
                entry => ToCamelCase(entry.Key),
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        return new UnprocessableEntityObjectResult(ErrorResponse.Validation(errors));
    };
});

builder.Services.AddFeatureServices();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Host=127.0.0.1;Port=5432;Database=simonjp;Username=admin;Password=admin";

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

MockSeed.Apply(app.Services);

app.MapControllers();

app.MapGet("/health/db", async (AppDbContext db, CancellationToken cancellationToken) =>
{
    var version = await db.Database
        .SqlQueryRaw<string>("select version() as \"Value\"")
        .SingleAsync(cancellationToken);

    return Results.Ok(new { status = "ok", database = version });
});

app.Run();

static string ToCamelCase(string value)
{
    return string.IsNullOrEmpty(value) ? value : char.ToLowerInvariant(value[0]) + value[1..];
}

public partial class Program { }
