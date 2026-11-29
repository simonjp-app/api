using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class PangkatGolonganEndpoints
{
    public static void MapPangkatGolongan(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/pangkat-golongan").WithTags("Master Data / Pangkat Golongan");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.PangkatGolongans
                .AsNoTracking()
                .OrderBy(pangkatGolongan => pangkatGolongan.Jenjang)
                .ThenBy(pangkatGolongan => pangkatGolongan.Golongan)
                .ThenBy(pangkatGolongan => pangkatGolongan.Ruang)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (PangkatGolonganInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new PangkatGolongan
            {
                Jenjang = input.Jenjang!,
                Pangkat = input.Pangkat!,
                Golongan = input.Golongan!,
                Ruang = input.Ruang!
            };

            db.PangkatGolongans.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/pangkat-golongan/{entity.Uuid}", entity);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.PangkatGolongans
                .AsNoTracking()
                .FirstOrDefaultAsync(pangkatGolongan => pangkatGolongan.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, PangkatGolonganInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.PangkatGolongans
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

            entity.Jenjang = input.Jenjang!;
            entity.Pangkat = input.Pangkat!;
            entity.Golongan = input.Golongan!;
            entity.Ruang = input.Ruang!;
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(entity);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.PangkatGolongans
                .FirstOrDefaultAsync(item => item.Uuid == uuid, cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.PangkatGolongans.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }
}
