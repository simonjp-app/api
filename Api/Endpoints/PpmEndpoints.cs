using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class PpmEndpoints
{
    public static void MapPpm(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/ppm").WithTags("PPM");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.Ppms
                .AsNoTracking()
                .Include(ppm => ppm.Pegawai)
                .OrderByDescending(ppm => ppm.TanggalPelaksanaan)
                .ThenBy(ppm => ppm.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (PpmInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var (errors, pegawai) = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new Ppm
            {
                PegawaiId = pegawai!.Id,
                NomorSurat = input.NomorSurat!,
                MateriPengembangan = input.MateriPengembangan!,
                TanggalPelaksanaan = input.TanggalPelaksanaan!.Value,
                JumlahJamPelatihan = input.JumlahJamPelatihan!.Value
            };

            db.Ppms.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var created = await db.Ppms
                .AsNoTracking()
                .Include(ppm => ppm.Pegawai)
                .FirstAsync(ppm => ppm.Uuid == entity.Uuid, cancellationToken);

            return Results.Created($"/ppm/{entity.Uuid}", created);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Ppms
                .AsNoTracking()
                .Include(ppm => ppm.Pegawai)
                .FirstOrDefaultAsync(ppm => ppm.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, PpmInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Ppms
                .FirstOrDefaultAsync(ppm => ppm.Uuid == uuid, cancellationToken);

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
            entity.NomorSurat = input.NomorSurat!;
            entity.MateriPengembangan = input.MateriPengembangan!;
            entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
            entity.JumlahJamPelatihan = input.JumlahJamPelatihan!.Value;
            await db.SaveChangesAsync(cancellationToken);

            var updated = await db.Ppms
                .AsNoTracking()
                .Include(ppm => ppm.Pegawai)
                .FirstAsync(ppm => ppm.Uuid == uuid, cancellationToken);

            return Results.Ok(updated);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Ppms
                .FirstOrDefaultAsync(ppm => ppm.Uuid == uuid, cancellationToken);

            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Ppms.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static async Task<(Dictionary<string, string[]>? Errors, PegawaiRingkas? Pegawai)> ValidateAsync(
        PpmInput input,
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
