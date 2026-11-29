using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class DiklatEndpoints
{
    private const string Route = "/diklat";

    public static void MapDiklat(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route).WithTags("Diklat");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await Query(db)
                .OrderByDescending(diklat => diklat.DariTanggalPelaksanaan)
                .ThenBy(diklat => diklat.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (DiklatInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new Diklat();
            Apply(input, entity);
            db.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var created = await Query(db).SingleAsync(diklat => diklat.Uuid == entity.Uuid, cancellationToken);
            return Results.Created($"{Route}/{entity.Uuid}", created);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await Query(db).SingleOrDefaultAsync(diklat => diklat.Uuid == uuid, cancellationToken);
            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, DiklatInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Diklats.FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var errors = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            Apply(input, entity);
            await db.SaveChangesAsync(cancellationToken);

            var updated = await Query(db).SingleAsync(diklat => diklat.Uuid == uuid, cancellationToken);
            return Results.Ok(updated);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Diklats.FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static IQueryable<Diklat> Query(AppDbContext db)
    {
        return db.Diklats
            .AsNoTracking()
            .Include(diklat => diklat.Pegawai)
            .Include(diklat => diklat.JenisPelatihan);
    }

    private static void Apply(DiklatInput input, Diklat entity)
    {
        entity.PegawaiUuid = input.PegawaiUuid!.Value;
        entity.JenisPelatihanUuid = input.JenisPelatihanUuid!.Value;
        entity.NomorSurat = input.NomorSurat!;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.DariTanggalPelaksanaan = input.DariTanggalPelaksanaan!.Value;
        entity.SampaiTanggalPelaksanaan = input.SampaiTanggalPelaksanaan!.Value;
        entity.JumlahJamPelatihan = input.JumlahJamPelatihan!.Value;
        entity.Filename = input.Filename;
    }

    private static async Task<Dictionary<string, string[]>?> ValidateAsync(
        DiklatInput input,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return errors;
        }

        var validationErrors = new Dictionary<string, string[]>();

        if (input.SampaiTanggalPelaksanaan < input.DariTanggalPelaksanaan)
        {
            validationErrors["sampai_tanggal_pelaksanaan"] =
                ["Tidak boleh lebih awal dari dari_tanggal_pelaksanaan."];
        }

        if (!await db.Pegawais.AnyAsync(pegawai => pegawai.Uuid == input.PegawaiUuid!.Value, cancellationToken))
        {
            validationErrors["pegawai_uuid"] = ["Pegawai tidak ditemukan."];
        }

        if (!await db.JenisPelatihans.AnyAsync(
                jenisPelatihan => jenisPelatihan.Uuid == input.JenisPelatihanUuid!.Value,
                cancellationToken))
        {
            validationErrors["jenis_pelatihan_uuid"] = ["Jenis pelatihan tidak ditemukan."];
        }

        return validationErrors.Count == 0 ? null : validationErrors;
    }
}
