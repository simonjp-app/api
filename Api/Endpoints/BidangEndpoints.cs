using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class BidangEndpoints
{
    public static void MapBidang(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/bidang").WithTags("Master Data / Bidang");

        group.MapGet("", async (AppDbContext db, CancellationToken cancellationToken) =>
        {
            var items = await db.Bidangs
                .AsNoTracking()
                .OrderBy(bidang => bidang.NamaBidang)
                .ToListAsync(cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (BidangInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var entity = new Bidang { NamaBidang = input.Bidang! };
            db.Bidangs.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/bidang/{entity.Uuid}", entity);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Bidangs
                .AsNoTracking()
                .FirstOrDefaultAsync(bidang => bidang.Uuid == uuid, cancellationToken);

            return entity is null ? ApiResults.NotFound() : Results.Ok(entity);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, BidangInput input, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Bidangs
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

            entity.NamaBidang = input.Bidang!;
            await db.SaveChangesAsync(cancellationToken);

            return Results.Ok(entity);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, AppDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.Bidangs
                .FirstOrDefaultAsync(item => item.Uuid == uuid, cancellationToken);
            if (entity is null)
            {
                return ApiResults.NotFound();
            }

            db.Bidangs.Remove(entity);
            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        });
    }
}
