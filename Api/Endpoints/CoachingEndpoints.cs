using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class CoachingEndpoints
{
    public static void MapCoaching(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/coaching").WithTags("Coaching");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.Coachings
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .OrderByDescending(pelatihan => pelatihan.TanggalPelaksanaan)
                .ThenBy(pelatihan => pelatihan.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (CoachingInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var (errors, pegawai) = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new Coaching
            {
                PegawaiId = pegawai!.Id,
                MateriPengembangan = input.MateriPengembangan!,
                TanggalPelaksanaan = input.TanggalPelaksanaan!.Value,
                JumlahJam = input.JumlahJam!.Value,
                Filename = input.Filename
            };

            db.Coachings.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var created = await db.Coachings
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .FirstAsync(pelatihan => pelatihan.Uuid == entity.Uuid, cancellationToken);

            return Results.Created($"/coaching/{entity.Uuid}", created);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Coachings
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, CoachingInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Coachings
                .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);

            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var (errors, pegawai) = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            entity.PegawaiId = pegawai!.Id;
            entity.MateriPengembangan = input.MateriPengembangan!;
            entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
            entity.JumlahJam = input.JumlahJam!.Value;
            entity.Filename = input.Filename;
            await db.SaveChangesAsync(cancellationToken);

            var updated = await db.Coachings
                .AsNoTracking()
                .Include(pelatihan => pelatihan.Pegawai)
                .FirstAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);

            return Results.Ok(updated);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Coachings
                .FirstOrDefaultAsync(pelatihan => pelatihan.Uuid == uuid, cancellationToken);

            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Coachings.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static async Task<(Dictionary<string, string[]>? Errors, PegawaiRingkas? Pegawai)> ValidateAsync(
        CoachingInput input,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return (errors, null);
        }

        var pegawai = await db.Pegawais.FirstOrDefaultAsync(
            p => p.Uuid == input.PegawaiUuid!.Value,
            cancellationToken);

        if (pegawai is null)
        {
            return (new Dictionary<string, string[]>
            {
                ["pegawai_uuid"] = ["Pegawai tidak ditemukan."]
            }, null);
        }

        return (null, pegawai);
    }
}
