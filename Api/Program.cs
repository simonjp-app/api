using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

builder.Services.AddNpgsqlDataSource(connectionString);

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.MapGet("/health/db", async (NpgsqlDataSource dataSource, CancellationToken cancellationToken) =>
{
    await using var command = dataSource.CreateCommand("select version()");
    var version = (string?)await command.ExecuteScalarAsync(cancellationToken);

    return Results.Ok(new { status = "ok", database = version });
});

app.Run();

// Exposed so the integration tests can boot the app with WebApplicationFactory<Program>.
public partial class Program { }
