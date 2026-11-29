using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class MateriPpmEndpoints
{
    public static void MapMateriPpm(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/materi-ppm").WithTags("Materi PPM");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.MateriPpms
                .AsNoTracking()
                .OrderByDescending(materiPpm => materiPpm.TanggalPelaksanaan)
                .ThenBy(materiPpm => materiPpm.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (MateriPpmInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new MateriPpm
            {
                NomorSurat = input.NomorSurat,
                NamaPemateri = input.NamaPemateri,
                MateriPengembangan = input.MateriPengembangan!,
                TanggalPelaksanaan = input.TanggalPelaksanaan!.Value,
                LinkMateri = input.LinkMateri,
                LinkDokumentasi = input.LinkDokumentasi
            };

            db.MateriPpms.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/materi-ppm/{entity.Uuid}", entity);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.MateriPpms
                .AsNoTracking()
                .FirstOrDefaultAsync(materiPpm => materiPpm.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, MateriPpmInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.MateriPpms
                .FirstOrDefaultAsync(materiPpm => materiPpm.Uuid == uuid, cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            entity.NomorSurat = input.NomorSurat;
            entity.NamaPemateri = input.NamaPemateri;
            entity.MateriPengembangan = input.MateriPengembangan!;
            entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
            entity.LinkMateri = input.LinkMateri;
            entity.LinkDokumentasi = input.LinkDokumentasi;
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(entity);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.MateriPpms
                .FirstOrDefaultAsync(materiPpm => materiPpm.Uuid == uuid, cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.MateriPpms.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }
}
