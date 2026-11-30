using System.Text.Json;
using Api.Data;
using Api.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers(options => options.Filters.Add<BindingErrorFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    });

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
});

builder.Services.AddDomainServices();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Domain inputs are validated by InputValidation so the API keeps returning 422.
    options.SuppressModelStateInvalidFilter = true;
});

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.MapGet("/health/db", async (AppDbContext db, CancellationToken cancellationToken) =>
{
    var version = await db.Database
        .SqlQueryRaw<string>("select version() as \"Value\"")
        .SingleAsync(cancellationToken);

    return Results.Ok(new { status = "ok", database = version });
});

app.Run();

// Exposed so the integration tests can boot the app with WebApplicationFactory<Program>.
public partial class Program { }
