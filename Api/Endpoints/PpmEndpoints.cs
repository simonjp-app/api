using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class PpmEndpoints
{
    private const string Route = "/ppm";

    public static void MapPpm(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route).WithTags("PPM");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await Query(db)
                .OrderByDescending(ppm => ppm.TanggalPelaksanaan)
                .ThenBy(ppm => ppm.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (PpmInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new Ppm();
            Apply(input, entity);
            db.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var created = await Query(db).SingleAsync(ppm => ppm.Uuid == entity.Uuid, cancellationToken);
            return Results.Created($"{Route}/{entity.Uuid}", created);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await Query(db).SingleOrDefaultAsync(ppm => ppm.Uuid == uuid, cancellationToken);
            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, PpmInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Ppms.FindAsync([uuid], cancellationToken);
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

            var updated = await Query(db).SingleAsync(ppm => ppm.Uuid == uuid, cancellationToken);
            return Results.Ok(updated);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Ppms.FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static IQueryable<Ppm> Query(AppDbContext db)
    {
        return db.Ppms.AsNoTracking().Include(ppm => ppm.Pegawai);
    }

    private static void Apply(PpmInput input, Ppm entity)
    {
        entity.PegawaiUuid = input.PegawaiUuid!.Value;
        entity.NomorSurat = input.NomorSurat!;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
        entity.JumlahJamPelatihan = input.JumlahJamPelatihan!.Value;
    }

    private static async Task<Dictionary<string, string[]>?> ValidateAsync(
        PpmInput input,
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

public static class MateriPpmEndpoints
{
    private const string Route = "/materi-ppm";

    public static void MapMateriPpm(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(Route).WithTags("Materi PPM");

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

            var entity = new MateriPpm();
            Apply(input, entity);
            db.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"{Route}/{entity.Uuid}", entity);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.MateriPpms.AsNoTracking().SingleOrDefaultAsync(item => item.Uuid == uuid, cancellationToken);
            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, MateriPpmInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.MateriPpms.FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            Apply(input, entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(entity);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.MateriPpms.FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static void Apply(MateriPpmInput input, MateriPpm entity)
    {
        entity.NomorSurat = input.NomorSurat;
        entity.NamaPemateri = input.NamaPemateri;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
        entity.LinkMateri = input.LinkMateri;
        entity.LinkDokumentasi = input.LinkDokumentasi;
    }
}
