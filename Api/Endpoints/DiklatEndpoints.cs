using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class DiklatEndpoints
{
    public static void MapDiklat(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/diklat").WithTags("Diklat");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.Diklats
                .AsNoTracking()
                .Include(diklat => diklat.Pegawai)
                .Include(diklat => diklat.JenisPelatihan)
                .OrderByDescending(diklat => diklat.DariTanggalPelaksanaan)
                .ThenBy(diklat => diklat.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (DiklatInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var (errors, pegawai, jenisPelatihan) = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new Diklat
            {
                PegawaiId = pegawai!.Id,
                JenisPelatihanId = jenisPelatihan!.Id,
                NomorSurat = input.NomorSurat!,
                MateriPengembangan = input.MateriPengembangan!,
                DariTanggalPelaksanaan = input.DariTanggalPelaksanaan!.Value,
                SampaiTanggalPelaksanaan = input.SampaiTanggalPelaksanaan!.Value,
                JumlahJamPelatihan = input.JumlahJamPelatihan!.Value,
                Filename = input.Filename
            };

            db.Diklats.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var created = await db.Diklats
                .AsNoTracking()
                .Include(diklat => diklat.Pegawai)
                .Include(diklat => diklat.JenisPelatihan)
                .FirstAsync(diklat => diklat.Uuid == entity.Uuid, cancellationToken);

            return Results.Created($"/diklat/{entity.Uuid}", created);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Diklats
                .AsNoTracking()
                .Include(diklat => diklat.Pegawai)
                .Include(diklat => diklat.JenisPelatihan)
                .FirstOrDefaultAsync(diklat => diklat.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, DiklatInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Diklats
                .FirstOrDefaultAsync(diklat => diklat.Uuid == uuid, cancellationToken);

            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var (errors, pegawai, jenisPelatihan) = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            entity.PegawaiId = pegawai!.Id;
            entity.JenisPelatihanId = jenisPelatihan!.Id;
            entity.NomorSurat = input.NomorSurat!;
            entity.MateriPengembangan = input.MateriPengembangan!;
            entity.DariTanggalPelaksanaan = input.DariTanggalPelaksanaan!.Value;
            entity.SampaiTanggalPelaksanaan = input.SampaiTanggalPelaksanaan!.Value;
            entity.JumlahJamPelatihan = input.JumlahJamPelatihan!.Value;
            entity.Filename = input.Filename;
            await db.SaveChangesAsync(cancellationToken);

            var updated = await db.Diklats
                .AsNoTracking()
                .Include(diklat => diklat.Pegawai)
                .Include(diklat => diklat.JenisPelatihan)
                .FirstAsync(diklat => diklat.Uuid == uuid, cancellationToken);

            return Results.Ok(updated);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Diklats
                .FirstOrDefaultAsync(diklat => diklat.Uuid == uuid, cancellationToken);

            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Diklats.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static async Task<(Dictionary<string, string[]>? Errors, PegawaiRingkas? Pegawai, JenisPelatihan? JenisPelatihan)> ValidateAsync(
        DiklatInput input,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return (errors, null, null);
        }

        var validationErrors = new Dictionary<string, string[]>();

        if (input.SampaiTanggalPelaksanaan < input.DariTanggalPelaksanaan)
        {
            validationErrors["sampai_tanggal_pelaksanaan"] =
                ["Tidak boleh lebih awal dari dari_tanggal_pelaksanaan."];
        }

        var pegawai = await db.Pegawais.FirstOrDefaultAsync(
            p => p.Uuid == input.PegawaiUuid!.Value,
            cancellationToken);

        if (pegawai is null)
        {
            validationErrors["pegawai_uuid"] = ["Pegawai tidak ditemukan."];
        }

        var jenisPelatihan = await db.JenisPelatihans.FirstOrDefaultAsync(
            j => j.Uuid == input.JenisPelatihanUuid!.Value,
            cancellationToken);

        if (jenisPelatihan is null)
        {
            validationErrors["jenis_pelatihan_uuid"] = ["Jenis pelatihan tidak ditemukan."];
        }

        return validationErrors.Count == 0
            ? (null, pegawai, jenisPelatihan)
            : (validationErrors, null, null);
    }
}
