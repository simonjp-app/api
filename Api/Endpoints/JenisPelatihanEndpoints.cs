using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class JenisPelatihanEndpoints
{
    public static void MapJenisPelatihan(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/jenis-pelatihan").WithTags("Master Data / Jenis Pelatihan");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.JenisPelatihans
                .AsNoTracking()
                .OrderBy(jenisPelatihan => jenisPelatihan.NamaJenisPelatihan)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (JenisPelatihanInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new JenisPelatihan { NamaJenisPelatihan = input.JenisPelatihan! };
            db.JenisPelatihans.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/jenis-pelatihan/{entity.Uuid}", entity);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.JenisPelatihans
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, JenisPelatihanInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.JenisPelatihans
                .FirstOrDefaultAsync(item => item.Uuid == uuid, cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            entity.NamaJenisPelatihan = input.JenisPelatihan!;
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(entity);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.JenisPelatihans
                .FirstOrDefaultAsync(item => item.Uuid == uuid, cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.JenisPelatihans.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }
}
