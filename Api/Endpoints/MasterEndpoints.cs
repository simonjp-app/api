using Api.Data;
using Api.Models;
using Npgsql;
using NpgsqlTypes;

namespace Api.Endpoints;

public sealed class MasterTable<TDto, TInput>(
    string table,
    string orderBy,
    (string Name, NpgsqlDbType Type)[] columns,
    Func<NpgsqlDataReader, TDto> map,
    Func<TInput, object?[]> values)
    where TDto : IEntity
    where TInput : class
{
    public string Table { get; } = table;
    public string OrderBy { get; } = orderBy;
    public (string Name, NpgsqlDbType Type)[] Columns { get; } = columns;
    public Func<NpgsqlDataReader, TDto> Map { get; } = map;
    public Func<TInput, object?[]> Values { get; } = values;

    public string SelectList { get; } = "uuid, " + string.Join(", ", columns.Select(column => column.Name));

    public string SelectAllSql => $"SELECT {SelectList} FROM {Table} ORDER BY {OrderBy}";
    public string SelectOneSql => $"SELECT {SelectList} FROM {Table} WHERE uuid = @uuid";

    public string InsertSql =>
        $"INSERT INTO {Table} ({string.Join(", ", Columns.Select(column => column.Name))}) " +
        $"VALUES ({string.Join(", ", Columns.Select((_, index) => $"@p{index}"))}) " +
        $"RETURNING {SelectList}";

    public string UpdateSql =>
        $"UPDATE {Table} SET {string.Join(", ", Columns.Select((column, index) => $"{column.Name} = @p{index}"))}, " +
        "updated_at = now() WHERE uuid = @uuid";

    public void BindValues(NpgsqlParameterCollection parameters, TInput input)
    {
        var inputValues = Values(input);

        for (var index = 0; index < Columns.Length; index++)
        {
            parameters.Add(Database.Param($"p{index}", inputValues[index], Columns[index].Type));
        }
    }
}

public static class MasterEndpoints
{
    public static void MapMaster<TDto, TInput>(
        this IEndpointRouteBuilder app,
        string route,
        string tag,
        MasterTable<TDto, TInput> table,
        Database database)
        where TDto : IEntity
        where TInput : class
    {
        var group = app.MapGroup(route).WithTags(tag);

        group.MapGet("", async (CancellationToken cancellationToken) =>
        {
            var items = await database.QueryAsync(table.SelectAllSql, table.Map, cancellationToken: cancellationToken);
            return Results.Ok(items);
        });

        group.MapPost("", async (TInput input, CancellationToken cancellationToken) =>
        {
            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var created = await database.QueryAsync(
                table.InsertSql,
                table.Map,
                parameters => table.BindValues(parameters, input),
                cancellationToken);

            var item = created.Single();
            return Results.Created($"{route}/{item.Uuid}", item);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, CancellationToken cancellationToken) =>
        {
            var items = await database.QueryAsync(
                table.SelectOneSql,
                table.Map,
                parameters => parameters.AddWithValue("uuid", uuid),
                cancellationToken);

            return items.Count == 0 ? ApiResults.NotFound() : Results.Ok(items[0]);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, TInput input, CancellationToken cancellationToken) =>
        {
            if (!await database.ExistsAsync(table.Table, "uuid", uuid, cancellationToken))
            {
                return ApiResults.NotFound();
            }

            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            await database.ExecuteAsync(
                table.UpdateSql,
                parameters =>
                {
                    table.BindValues(parameters, input);
                    parameters.AddWithValue("uuid", uuid);
                },
                cancellationToken);

            var items = await database.QueryAsync(
                table.SelectOneSql,
                table.Map,
                parameters => parameters.AddWithValue("uuid", uuid),
                cancellationToken);

            return items.Count == 0 ? ApiResults.NotFound() : Results.Ok(items[0]);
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

    public static void MapMasterResources(this IEndpointRouteBuilder app, Database database)
    {
        app.MapMaster(
            "/bidang",
            "Master Data / Bidang",
            new MasterTable<Bidang, BidangInput>(
                "bidangs",
                "bidang",
                [("bidang", NpgsqlDbType.Varchar)],
                reader => new Bidang
                {
                    Uuid = reader.GetGuid(0),
                    NamaBidang = reader.GetString(1)
                },
                input => [input.Bidang]),
            database);

        app.MapMaster(
            "/jenis-pelatihan",
            "Master Data / Jenis Pelatihan",
            new MasterTable<JenisPelatihan, JenisPelatihanInput>(
                "jenis_pelatihans",
                "jenis_pelatihan",
                [("jenis_pelatihan", NpgsqlDbType.Varchar)],
                reader => new JenisPelatihan
                {
                    Uuid = reader.GetGuid(0),
                    NamaJenisPelatihan = reader.GetString(1)
                },
                input => [input.JenisPelatihan]),
            database);

        app.MapMaster(
            "/pangkat-golongan",
            "Master Data / Pangkat Golongan",
            new MasterTable<PangkatGolongan, PangkatGolonganInput>(
                "pangkat_golongans",
                "jenjang, golongan, ruang",
                [
                    ("jenjang", NpgsqlDbType.Varchar),
                    ("pangkat", NpgsqlDbType.Varchar),
                    ("golongan", NpgsqlDbType.Varchar),
                    ("ruang", NpgsqlDbType.Varchar)
                ],
                reader => new PangkatGolongan
                {
                    Uuid = reader.GetGuid(0),
                    Jenjang = reader.GetString(1),
                    Pangkat = reader.GetString(2),
                    Golongan = reader.GetString(3),
                    Ruang = reader.GetString(4)
                },
                input => [input.Jenjang, input.Pangkat, input.Golongan, input.Ruang]),
            database);
    }
}
