using Api.Data;
using Api.Models;
using Npgsql;
using NpgsqlTypes;

namespace Api.Endpoints;

public static class PpmEndpoints
{
    private const string Table = "ppms";
    private const string Route = "/ppm";

    private const string SelectSql =
        """
        SELECT pp.uuid, pp.pegawai_uuid, p.uuid, p.nip, p.nama,
               pp.nomor_surat, pp.materi_pengembangan,
               pp.tanggal_pelaksanaan, pp.jumlah_jam_pelatihan
        FROM ppms pp
        JOIN pegawais p ON p.uuid = pp.pegawai_uuid
        """;

    private const string InsertSql =
        """
        INSERT INTO ppms (
            pegawai_uuid, nomor_surat, materi_pengembangan, tanggal_pelaksanaan, jumlah_jam_pelatihan
        )
        VALUES (
            @pegawai_uuid, @nomor_surat, @materi_pengembangan, @tanggal_pelaksanaan, @jumlah_jam_pelatihan
        )
        RETURNING uuid
        """;

    private const string UpdateSql =
        """
        UPDATE ppms
        SET pegawai_uuid = @pegawai_uuid,
            nomor_surat = @nomor_surat,
            materi_pengembangan = @materi_pengembangan,
            tanggal_pelaksanaan = @tanggal_pelaksanaan,
            jumlah_jam_pelatihan = @jumlah_jam_pelatihan,
            updated_at = now()
        WHERE uuid = @uuid
        """;

    public static void MapPpm(this IEndpointRouteBuilder app, Database database)
    {
        var group = app.MapGroup(Route).WithTags("PPM");

        group.MapGet("", async (CancellationToken cancellationToken) =>
        {
            var items = await database.QueryAsync(
                $"{SelectSql} ORDER BY pp.tanggal_pelaksanaan DESC, pp.uuid",
                Map,
                cancellationToken: cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (PpmInput input, CancellationToken cancellationToken) =>
        {
            var errors = await ValidateAsync(input, database, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var uuid = await database.ScalarAsync<Guid>(
                InsertSql,
                parameters => BindInput(parameters, input),
                cancellationToken);

            var item = await GetAsync(uuid, database, cancellationToken);
            return Results.Created($"{Route}/{uuid}", item);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, CancellationToken cancellationToken) =>
        {
            var item = await GetAsync(uuid, database, cancellationToken);
            return item is null ? ApiResults.NotFound() : Results.Ok(item);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, PpmInput input, CancellationToken cancellationToken) =>
        {
            if (!await database.ExistsAsync(Table, "uuid", uuid, cancellationToken))
            {
                return ApiResults.NotFound();
            }

            var errors = await ValidateAsync(input, database, cancellationToken);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            await database.ExecuteAsync(
                UpdateSql,
                parameters =>
                {
                    BindInput(parameters, input);
                    parameters.AddWithValue("uuid", uuid);
                },
                cancellationToken);

            var item = await GetAsync(uuid, database, cancellationToken);
            return item is null ? ApiResults.NotFound() : Results.Ok(item);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, CancellationToken cancellationToken) =>
        {
            var affected = await database.ExecuteAsync(
                $"DELETE FROM {Table} WHERE uuid = @uuid",
                parameters => parameters.AddWithValue("uuid", uuid),
                cancellationToken);

            return affected == 0 ? ApiResults.NotFound() : Results.NoContent();
        });
    }

    private static Ppm Map(NpgsqlDataReader reader)
    {
        return new Ppm
        {
            Uuid = reader.GetGuid(0),
            PegawaiUuid = reader.GetGuid(1),
            Pegawai = new PegawaiRingkas
            {
                Uuid = reader.GetGuid(2),
                Nip = reader.GetString(3),
                Nama = reader.GetString(4)
            },
            NomorSurat = reader.GetString(5),
            MateriPengembangan = reader.GetString(6),
            TanggalPelaksanaan = reader.GetFieldValue<DateOnly>(7),
            JumlahJamPelatihan = reader.GetInt32(8)
        };
    }

    private static void BindInput(NpgsqlParameterCollection parameters, PpmInput input)
    {
        parameters.Add(Database.Param("pegawai_uuid", input.PegawaiUuid, NpgsqlDbType.Uuid));
        parameters.Add(Database.Param("nomor_surat", input.NomorSurat, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("materi_pengembangan", input.MateriPengembangan, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("tanggal_pelaksanaan", input.TanggalPelaksanaan, NpgsqlDbType.Date));
        parameters.Add(Database.Param("jumlah_jam_pelatihan", input.JumlahJamPelatihan, NpgsqlDbType.Integer));
    }

    private static async Task<Ppm?> GetAsync(
        Guid uuid,
        Database database,
        CancellationToken cancellationToken)
    {
        var items = await database.QueryAsync(
            $"{SelectSql} WHERE pp.uuid = @uuid",
            Map,
            parameters => parameters.AddWithValue("uuid", uuid),
            cancellationToken);

        return items.Count == 0 ? null : items[0];
    }

    private static async Task<Dictionary<string, string[]>?> ValidateAsync(
        PpmInput input,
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
}

public static class MateriPpmEndpoints
{
    private const string Table = "materi_ppms";
    private const string Route = "/materi-ppm";

    private const string SelectList =
        "uuid, nomor_surat, nama_pemateri, materi_pengembangan, tanggal_pelaksanaan, link_materi, link_dokumentasi";

    private const string InsertSql =
        """
        INSERT INTO materi_ppms (
            nomor_surat, nama_pemateri, materi_pengembangan, tanggal_pelaksanaan, link_materi, link_dokumentasi
        )
        VALUES (
            @nomor_surat, @nama_pemateri, @materi_pengembangan, @tanggal_pelaksanaan, @link_materi, @link_dokumentasi
        )
        RETURNING uuid
        """;

    private const string UpdateSql =
        """
        UPDATE materi_ppms
        SET nomor_surat = @nomor_surat,
            nama_pemateri = @nama_pemateri,
            materi_pengembangan = @materi_pengembangan,
            tanggal_pelaksanaan = @tanggal_pelaksanaan,
            link_materi = @link_materi,
            link_dokumentasi = @link_dokumentasi,
            updated_at = now()
        WHERE uuid = @uuid
        """;

    public static void MapMateriPpm(this IEndpointRouteBuilder app, Database database)
    {
        var group = app.MapGroup(Route).WithTags("Materi PPM");

        group.MapGet("", async (CancellationToken cancellationToken) =>
        {
            var items = await database.QueryAsync(
                $"SELECT {SelectList} FROM {Table} ORDER BY tanggal_pelaksanaan DESC, uuid",
                Map,
                cancellationToken: cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (MateriPpmInput input, CancellationToken cancellationToken) =>
        {
            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            var uuid = await database.ScalarAsync<Guid>(
                InsertSql,
                parameters => BindInput(parameters, input),
                cancellationToken);

            var item = await GetAsync(uuid, database, cancellationToken);
            return Results.Created($"{Route}/{uuid}", item);
        });

        group.MapGet("/{uuid:guid}", async (Guid uuid, CancellationToken cancellationToken) =>
        {
            var item = await GetAsync(uuid, database, cancellationToken);
            return item is null ? ApiResults.NotFound() : Results.Ok(item);
        });

        group.MapPut("/{uuid:guid}", async (Guid uuid, MateriPpmInput input, CancellationToken cancellationToken) =>
        {
            if (!await database.ExistsAsync(Table, "uuid", uuid, cancellationToken))
            {
                return ApiResults.NotFound();
            }

            var errors = InputValidation.Validate(input);
            if (errors is not null)
            {
                return ApiResults.Validation(errors);
            }

            await database.ExecuteAsync(
                UpdateSql,
                parameters =>
                {
                    BindInput(parameters, input);
                    parameters.AddWithValue("uuid", uuid);
                },
                cancellationToken);

            var item = await GetAsync(uuid, database, cancellationToken);
            return item is null ? ApiResults.NotFound() : Results.Ok(item);
        });

        group.MapDelete("/{uuid:guid}", async (Guid uuid, CancellationToken cancellationToken) =>
        {
            var affected = await database.ExecuteAsync(
                $"DELETE FROM {Table} WHERE uuid = @uuid",
                parameters => parameters.AddWithValue("uuid", uuid),
                cancellationToken);

            return affected == 0 ? ApiResults.NotFound() : Results.NoContent();
        });
    }

    private static MateriPpm Map(NpgsqlDataReader reader)
    {
        return new MateriPpm
        {
            Uuid = reader.GetGuid(0),
            NomorSurat = reader.IsDBNull(1) ? null : reader.GetString(1),
            NamaPemateri = reader.IsDBNull(2) ? null : reader.GetString(2),
            MateriPengembangan = reader.GetString(3),
            TanggalPelaksanaan = reader.GetFieldValue<DateOnly>(4),
            LinkMateri = reader.IsDBNull(5) ? null : reader.GetString(5),
            LinkDokumentasi = reader.IsDBNull(6) ? null : reader.GetString(6)
        };
    }

    private static void BindInput(NpgsqlParameterCollection parameters, MateriPpmInput input)
    {
        parameters.Add(Database.Param("nomor_surat", input.NomorSurat, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("nama_pemateri", input.NamaPemateri, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("materi_pengembangan", input.MateriPengembangan, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("tanggal_pelaksanaan", input.TanggalPelaksanaan, NpgsqlDbType.Date));
        parameters.Add(Database.Param("link_materi", input.LinkMateri, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("link_dokumentasi", input.LinkDokumentasi, NpgsqlDbType.Varchar));
    }

    private static async Task<MateriPpm?> GetAsync(
        Guid uuid,
        Database database,
        CancellationToken cancellationToken)
    {
        var items = await database.QueryAsync(
            $"SELECT {SelectList} FROM {Table} WHERE uuid = @uuid",
            Map,
            parameters => parameters.AddWithValue("uuid", uuid),
            cancellationToken);

        return items.Count == 0 ? null : items[0];
    }
}
