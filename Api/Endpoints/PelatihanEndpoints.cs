using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public sealed class PelatihanResource<TEntity>(
    string route,
    string tag,
    Func<PelatihanInput, TEntity> create,
    Action<PelatihanInput, TEntity> update)
    where TEntity : PelatihanRecord
{
    public string Route { get; } = route;
    public string Tag { get; } = tag;
    public Func<PelatihanInput, TEntity> Create { get; } = create;
    public Action<PelatihanInput, TEntity> Update { get; } = update;
}

public static class PelatihanEndpoints
{
    public static void MapPelatihan<TEntity>(
        this IEndpointRouteBuilder app,
        PelatihanResource<TEntity> resource)
        where TEntity : PelatihanRecord
    {
        var group = app.MapGroup(resource.Route).WithTags(resource.Tag);

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await Query<TEntity>(db)
                .OrderByDescending(item => item.TanggalPelaksanaan)
                .ThenBy(item => item.Uuid)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (PelatihanInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = resource.Create(input);
            db.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            var created = await Query<TEntity>(db).SingleAsync(item => item.Uuid == entity.Uuid, cancellationToken);
            return Results.Created($"{resource.Route}/{entity.Uuid}", created);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await Query<TEntity>(db).SingleOrDefaultAsync(item => item.Uuid == uuid, cancellationToken);
            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, PelatihanInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>().FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var errors = await ValidateAsync(input, db, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            resource.Update(input, entity);
            await db.SaveChangesAsync(cancellationToken);

            var updated = await Query<TEntity>(db).SingleAsync(item => item.Uuid == uuid, cancellationToken);
            return Results.Ok(updated);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>().FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }

    private static IQueryable<TEntity> Query<TEntity>(AppDbContext db)
        where TEntity : PelatihanRecord
    {
        return db.Set<TEntity>().AsNoTracking().Include(item => item.Pegawai);
    }

    private static async Task<Dictionary<string, string[]>?> ValidateAsync(
        PelatihanInput input,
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

    public static void MapPelatihanResources(this IEndpointRouteBuilder app)
    {
        app.MapPelatihan(new PelatihanResource<BelajarMandiri>(
            "/belajar-mandiri",
            "Belajar Mandiri",
            CreatePelatihan<BelajarMandiri>,
            UpdatePelatihan));

        app.MapPelatihan(new PelatihanResource<Coaching>(
            "/coaching",
            "Coaching",
            CreatePelatihan<Coaching>,
            UpdatePelatihan));

        app.MapPelatihan(new PelatihanResource<Lc>(
            "/lc",
            "LC",
            CreatePelatihan<Lc>,
            UpdatePelatihan));

        app.MapPelatihan(new PelatihanResource<Mentoring>(
            "/mentoring",
            "Mentoring",
            CreatePelatihan<Mentoring>,
            UpdatePelatihan));

        app.MapPelatihan(new PelatihanResource<Seminar>(
            "/seminar",
            "Seminar",
            CreatePelatihan<Seminar>,
            UpdatePelatihan));

        app.MapPelatihan(new PelatihanResource<Webinar>(
            "/webinar",
            "Webinar",
            CreatePelatihan<Webinar>,
            UpdatePelatihan));

        app.MapPelatihan(new PelatihanResource<Workshop>(
            "/workshop",
            "Workshop",
            CreatePelatihan<Workshop>,
            UpdatePelatihan));
    }

    private static TEntity CreatePelatihan<TEntity>(PelatihanInput input)
        where TEntity : PelatihanRecord, new()
    {
        var entity = new TEntity();
        UpdatePelatihan(input, entity);
        return entity;
    }

    private static void UpdatePelatihan(PelatihanInput input, PelatihanRecord entity)
    {
        entity.PegawaiUuid = input.PegawaiUuid!.Value;
        entity.MateriPengembangan = input.MateriPengembangan!;
        entity.TanggalPelaksanaan = input.TanggalPelaksanaan!.Value;
        entity.JumlahJam = input.JumlahJam!.Value;
        entity.Filename = input.Filename;
    }
}
