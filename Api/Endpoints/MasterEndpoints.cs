using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public sealed class MasterResource<TEntity, TInput>(
    string route,
    string tag,
    Func<TInput, TEntity> create,
    Action<TInput, TEntity> update,
    Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> order)
    where TEntity : class, IEntity
    where TInput : class
{
    public string Route { get; } = route;
    public string Tag { get; } = tag;
    public Func<TInput, TEntity> Create { get; } = create;
    public Action<TInput, TEntity> Update { get; } = update;
    public Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> Order { get; } = order;
}

public static class MasterEndpoints
{
    public static void MapMaster<TEntity, TInput>(
        this IEndpointRouteBuilder app,
        MasterResource<TEntity, TInput> resource)
        where TEntity : class, IEntity
        where TInput : class
    {
        var group = app.MapGroup(resource.Route).WithTags(resource.Tag);

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await resource.Order(db.Set<TEntity>().AsNoTracking()).ToListAsync(cancellationToken);
            return Results.Ok(items);
        });

        group.MapPost("", async (TInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = resource.Create(input);
            db.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"{resource.Route}/{entity.Uuid}", entity);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>().AsNoTracking().SingleOrDefaultAsync(item => item.Uuid == uuid, cancellationToken);
            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, TInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Set<TEntity>().FindAsync([uuid], cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            resource.Update(input, entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(entity);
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

    public static void MapMasterResources(this IEndpointRouteBuilder app)
    {
        app.MapMaster(new MasterResource<Bidang, BidangInput>(
            "/bidang",
            "Master Data / Bidang",
            input => new Bidang { NamaBidang = input.Bidang! },
            (input, entity) => entity.NamaBidang = input.Bidang!,
            query => query.OrderBy(entity => entity.NamaBidang)));

        app.MapMaster(new MasterResource<JenisPelatihanRingkas, JenisPelatihanInput>(
            "/jenis-pelatihan",
            "Master Data / Jenis Pelatihan",
            input => new JenisPelatihanRingkas { JenisPelatihan = input.JenisPelatihan! },
            (input, entity) => entity.JenisPelatihan = input.JenisPelatihan!,
            query => query.OrderBy(entity => entity.JenisPelatihan)));

        app.MapMaster(new MasterResource<PangkatGolongan, PangkatGolonganInput>(
            "/pangkat-golongan",
            "Master Data / Pangkat Golongan",
            input => new PangkatGolongan
            {
                Jenjang = input.Jenjang!,
                Pangkat = input.Pangkat!,
                Golongan = input.Golongan!,
                Ruang = input.Ruang!
            },
            (input, entity) =>
            {
                entity.Jenjang = input.Jenjang!;
                entity.Pangkat = input.Pangkat!;
                entity.Golongan = input.Golongan!;
                entity.Ruang = input.Ruang!;
            },
            query => query.OrderBy(entity => entity.Jenjang)
                .ThenBy(entity => entity.Golongan)
                .ThenBy(entity => entity.Ruang)));
    }
}
