using System.Text.Json;
using Api.Data;
using Api.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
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

app.MapBidang();
app.MapJenisPelatihan();
app.MapPangkatGolongan();
app.MapBelajarMandiri();
app.MapCoaching();
app.MapLc();
app.MapMentoring();
app.MapSeminar();
app.MapWebinar();
app.MapWorkshop();
app.MapDiklat();
app.MapPpm();
app.MapMateriPpm();

app.Run();

// Exposed so the integration tests can boot the app with WebApplicationFactory<Program>.
public partial class Program { }
