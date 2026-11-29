using Api.Data;
using Api.Models;
using Npgsql;
using NpgsqlTypes;

namespace Api.Endpoints;

public sealed class PelatihanTable(string table, string route, string tag)
{
    public string Table { get; } = table;
    public string Route { get; } = route;
    public string Tag { get; } = tag;

    public string SelectSql =>
        $"""
         SELECT t.uuid, t.pegawai_uuid, p.uuid, p.nip, p.nama,
                t.materi_pengembangan, t.tanggal_pelaksanaan, t.jumlah_jam, t.filename
         FROM {Table} t
         JOIN pegawais p ON p.uuid = t.pegawai_uuid
         """;

    public string SelectAllSql => $"{SelectSql} ORDER BY t.tanggal_pelaksanaan DESC, t.uuid";

    public string SelectOneSql => $"{SelectSql} WHERE t.uuid = @uuid";

    public string InsertSql =>
        $"""
         INSERT INTO {Table} (pegawai_uuid, materi_pengembangan, tanggal_pelaksanaan, jumlah_jam, filename)
         VALUES (@pegawai_uuid, @materi_pengembangan, @tanggal_pelaksanaan, @jumlah_jam, @filename)
         RETURNING uuid
         """;

    public string UpdateSql =>
        $"""
         UPDATE {Table}
         SET pegawai_uuid = @pegawai_uuid,
             materi_pengembangan = @materi_pengembangan,
             tanggal_pelaksanaan = @tanggal_pelaksanaan,
             jumlah_jam = @jumlah_jam,
             filename = @filename,
             updated_at = now()
         WHERE uuid = @uuid
         """;

    public static PelatihanRecord Map(NpgsqlDataReader reader)
    {
        return new PelatihanRecord
        {
            Uuid = reader.GetGuid(0),
            PegawaiUuid = reader.GetGuid(1),
            Pegawai = new PegawaiRingkas
            {
                Uuid = reader.GetGuid(2),
                Nip = reader.GetString(3),
                Nama = reader.GetString(4)
            },
            MateriPengembangan = reader.GetString(5),
            TanggalPelaksanaan = reader.GetFieldValue<DateOnly>(6),
            JumlahJam = reader.GetInt32(7),
            Filename = reader.IsDBNull(8) ? null : reader.GetString(8)
        };
    }

    public static void BindInput(NpgsqlParameterCollection parameters, PelatihanInput input)
    {
        parameters.Add(Database.Param("pegawai_uuid", input.PegawaiUuid, NpgsqlDbType.Uuid));
        parameters.Add(Database.Param("materi_pengembangan", input.MateriPengembangan, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("tanggal_pelaksanaan", input.TanggalPelaksanaan, NpgsqlDbType.Date));
        parameters.Add(Database.Param("jumlah_jam", input.JumlahJam, NpgsqlDbType.Integer));
        parameters.Add(Database.Param("filename", input.Filename, NpgsqlDbType.Varchar));
    }
}

public static class PelatihanEndpoints
{
    public static void MapPelatihan(this IEndpointRouteBuilder app, PelatihanTable table, Database database)
    {
        var group = app.MapGroup(table.Route).WithTags(table.Tag);

        group.MapGet("", async (CancellationToken cancellationToken) =>
        {
            var items = await database.QueryAsync(table.SelectAllSql, PelatihanTable.Map, cancellationToken: cancellationToken);
            return Results.Ok(items);
        });

        group.MapPost("", async (PelatihanInput input, CancellationToken cancellationToken) =>
        {
            var errors = await ValidateAsync(input, database, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var uuid = await database.ScalarAsync<Guid>(
                table.InsertSql,
                parameters => PelatihanTable.BindInput(parameters, input),
                cancellationToken);

            var item = await GetAsync(table, uuid, database, cancellationToken);
            return Results.Created($"{table.Route}/{uuid}", item);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, CancellationToken cancellationToken) =>
        {
            var item = await GetAsync(table, uuid, database, cancellationToken);
            return item is null ? ApiResults.NotFound() : Results.Ok(item);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, PelatihanInput input, CancellationToken cancellationToken) =>
        {
            if (!await database.ExistsAsync(table.Table, "uuid", uuid, cancellationToken))
            {
                return ApiResults.NotFound();
            }

            var errors = await ValidateAsync(input, database, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            await database.ExecuteAsync(
                table.UpdateSql,
                parameters =>
                {
                    PelatihanTable.BindInput(parameters, input);
                    parameters.AddWithValue("uuid", uuid);
                },
                cancellationToken);

            var item = await GetAsync(table, uuid, database, cancellationToken);
            return item is null ? ApiResults.NotFound() : Results.Ok(item);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, CancellationToken cancellationToken) =>
        {
            var affected = await database.ExecuteAsync(
                $"DELETE FROM {table.Table} WHERE uuid = @uuid",
                parameters => parameters.AddWithValue("uuid", uuid),
                cancellationToken);

            return affected == 0 ? ApiResults.NotFound() : Results.NoContent();
        });
    }

    private static async Task<PelatihanRecord?> GetAsync(
        PelatihanTable table,
        Guid uuid,
        Database database,
        CancellationToken cancellationToken)
    {
        var items = await database.QueryAsync(
            table.SelectOneSql,
            PelatihanTable.Map,
            parameters => parameters.AddWithValue("uuid", uuid),
            cancellationToken);

        return items.Count == 0 ? null : items[0];
    }

    private static async Task<Dictionary<string, string[]>?> ValidateAsync(
        PelatihanInput input,
        Database database,
        CancellationToken cancellationToken)
    {
        var errors = InputValidation.Validate(input);
        if (errors is not null)
        {
            return errors;
        }

        if (!await database.ExistsAsync("pegawais", "uuid", input.PegawaiUuid!.Value, cancellationToken))
        {
            return new Dictionary<string, string[]>
            {
                ["pegawai_uuid"] = ["Pegawai tidak ditemukan."]
            };
        }

        return null;
    }

    public static void MapPelatihanResources(this IEndpointRouteBuilder app, Database database)
    {
        app.MapPelatihan(new PelatihanTable("belajar_mandiris", "/belajar-mandiri", "Belajar Mandiri"), database);
        app.MapPelatihan(new PelatihanTable("coachings", "/coaching", "Coaching"), database);
        app.MapPelatihan(new PelatihanTable("lcs", "/lc", "LC"), database);
        app.MapPelatihan(new PelatihanTable("mentorings", "/mentoring", "Mentoring"), database);
        app.MapPelatihan(new PelatihanTable("seminars", "/seminar", "Seminar"), database);
        app.MapPelatihan(new PelatihanTable("webinars", "/webinar", "Webinar"), database);
        app.MapPelatihan(new PelatihanTable("workshops", "/workshop", "Workshop"), database);
    }
}
