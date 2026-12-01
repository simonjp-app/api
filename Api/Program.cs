using Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapGet("/health/db", async (AppDbContext db, CancellationToken cancellationToken) =>
{
    var version = await db.Database
        .SqlQueryRaw<string>("select version() as \"Value\"")
        .SingleAsync(cancellationToken);

    return Results.Ok(new { status = "ok", database = version });
});

app.Run();
