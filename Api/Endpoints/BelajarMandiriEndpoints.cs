using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class BelajarMandiriEndpoints
{
    public static void MapBelajarMandiri(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/belajar-mandiri").WithTags("Belajar Mandiri");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.BelajarMandiris
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan)
                .ThenBy(pelatihan => pelatihan.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (BelajarMandiriInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new BelajarMandiri
            {
                PegawaiUuid = input.PegawaiUuid!.Value,
                MateriPengembangan = input.MateriPengembangan!,
                TanggalPelaksanaan = input.TanggalPelaksanaan!.Value,
                JumlahJam = input.JumlahJam!.Value,
                Filename = input.Filename
            };

            db.BelajarMandiris.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var created = await db.BelajarMandiris
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .SingleAsync(pelatihan => pelatihan.Uuid == entity.Uuid, cancellationToken);

            return Results.Created("/belajar-mandiri/{entity.Uuid}", created);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.BelajarMandiris
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .SingleOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, BelajarMandiriInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.BelajarMandiris.FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var errors = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            entity.PegawaiUuid = input.PegawaiUuid!.Value;
            entity.MateriPengembangan = input.MateriPengembangan!;
            entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
            entity.JumlahJam = input.JumlahJam!.Value;
            entity.Filename = input.Filename;
            await db.SaveChangesAsync(cancellationToken);

            var updated = await db.BelajarMandiris
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .SingleAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);

            return Results.Ok(updated);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.BelajarMandiris.FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.BelajarMandiris.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static async Task<Dictionary<string, string[]>?> ValidateAsync(
        BelajarMandiriInput input,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return errors;
        }

        if (!await db.Pegawais.AnyAsync(pegawai => pegawai.Uuid == input.PegawaiUuid!.Value, cancellationToken))
        {
            return new Dictionary<string, string[]>
            {
                ["pegawai_uuid"] = ["Pegawai tidak ditemukan."]
            };
        }

        return null;
    }
}
