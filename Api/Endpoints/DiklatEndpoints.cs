using Api.Data;
using Api.Models;
using Npgsql;
using NpgsqlTypes;

namespace Api.Endpoints;

public static class DiklatEndpoints
{
    private const string Table = "diklats";
    private const string Route = "/diklat";

    private const string SelectSql =
        """
        SELECT d.uuid, d.pegawai_uuid, p.uuid, p.nip, p.nama,
               d.jenis_pelatihan_uuid, j.uuid, j.jenis_pelatihan,
               d.nomor_surat, d.materi_pengembangan,
               d.dari_tanggal_pelaksanaan, d.sampai_tanggal_pelaksanaan,
               d.jumlah_jam_pelatihan, d.filename
        FROM diklats d
        JOIN pegawais p ON p.uuid = d.pegawai_uuid
        JOIN jenis_pelatihans j ON j.uuid = d.jenis_pelatihan_uuid
        """;

    private const string InsertSql =
        """
        INSERT INTO diklats (
            pegawai_uuid, jenis_pelatihan_uuid, nomor_surat, materi_pengembangan,
            dari_tanggal_pelaksanaan, sampai_tanggal_pelaksanaan, jumlah_jam_pelatihan, filename
        )
        VALUES (
            @pegawai_uuid, @jenis_pelatihan_uuid, @nomor_surat, @materi_pengembangan,
            @dari_tanggal_pelaksanaan, @sampai_tanggal_pelaksanaan, @jumlah_jam_pelatihan, @filename
        )
        RETURNING uuid
        """;

    private const string UpdateSql =
        """
        UPDATE diklats
        SET pegawai_uuid = @pegawai_uuid,
            jenis_pelatihan_uuid = @jenis_pelatihan_uuid,
            nomor_surat = @nomor_surat,
            materi_pengembangan = @materi_pengembangan,
            dari_tanggal_pelaksanaan = @dari_tanggal_pelaksanaan,
            sampai_tanggal_pelaksanaan = @sampai_tanggal_pelaksanaan,
            jumlah_jam_pelatihan = @jumlah_jam_pelatihan,
            filename = @filename,
            updated_at = now()
        WHERE uuid = @uuid
        """;

    public static void MapDiklat(this IEndpointRouteBuilder app, Database database)
    {
        var group = app.MapGroup(Route).WithTags("Diklat");

        group.MapGet("", async (CancellationToken cancellationToken) =>
        {
            var items = await database.QueryAsync(
                $"{SelectSql} ORDER BY d.dari_tanggal_pelaksanaan DESC, d.uuid",
                Map,
                cancellationToken: cancellationToken);

            return Results.Ok(items);
        });

        group.MapPost("", async (DiklatInput input, CancellationToken cancellationToken) =>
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

        group.MapPut("/{uuid:guid}", async (Guid uuid, DiklatInput input, CancellationToken cancellationToken) =>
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

    private static Diklat Map(NpgsqlDataReader reader)
    {
        return new Diklat
        {
            Uuid = reader.GetGuid(0),
            PegawaiUuid = reader.GetGuid(1),
            Pegawai = new PegawaiRingkas
            {
                Uuid = reader.GetGuid(2),
                Nip = reader.GetString(3),
                Nama = reader.GetString(4)
            },
            JenisPelatihanUuid = reader.GetGuid(5),
            JenisPelatihan = new JenisPelatihanRingkas
            {
                Uuid = reader.GetGuid(6),
                JenisPelatihan = reader.GetString(7)
            },
            NomorSurat = reader.GetString(8),
            MateriPengembangan = reader.GetString(9),
            DariTanggalPelaksanaan = reader.GetFieldValue<DateOnly>(10),
            SampaiTanggalPelaksanaan = reader.GetFieldValue<DateOnly>(11),
            JumlahJamPelatihan = reader.GetInt32(12),
            Filename = reader.IsDBNull(13) ? null : reader.GetString(13)
        };
    }

    private static void BindInput(NpgsqlParameterCollection parameters, DiklatInput input)
    {
        parameters.Add(Database.Param("pegawai_uuid", input.PegawaiUuid, NpgsqlDbType.Uuid));
        parameters.Add(Database.Param("jenis_pelatihan_uuid", input.JenisPelatihanUuid, NpgsqlDbType.Uuid));
        parameters.Add(Database.Param("nomor_surat", input.NomorSurat, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("materi_pengembangan", input.MateriPengembangan, NpgsqlDbType.Varchar));
        parameters.Add(Database.Param("dari_tanggal_pelaksanaan", input.DariTanggalPelaksanaan, NpgsqlDbType.Date));
        parameters.Add(Database.Param("sampai_tanggal_pelaksanaan", input.SampaiTanggalPelaksanaan, NpgsqlDbType.Date));
        parameters.Add(Database.Param("jumlah_jam_pelatihan", input.JumlahJamPelatihan, NpgsqlDbType.Integer));
        parameters.Add(Database.Param("filename", input.Filename, NpgsqlDbType.Varchar));
    }

    private static async Task<Diklat?> GetAsync(
        Guid uuid,
        Database database,
        CancellationToken cancellationToken)
    {
        var items = await database.QueryAsync(
            $"{SelectSql} WHERE d.uuid = @uuid",
            Map,
            parameters => parameters.AddWithValue("uuid", uuid),
            cancellationToken);

        return items.Count == 0 ? null : items[0];
    }

    private static async Task<Dictionary<string, string[]>?> ValidateAsync(
        DiklatInput input,
        Database database,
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

        if (!await database.ExistsAsync("pegawais", "uuid", input.PegawaiUuid!.Value, cancellationToken))
        {
            validationErrors["pegawai_uuid"] = ["Pegawai tidak ditemukan."];
        }

        if (!await database.ExistsAsync(
                "jenis_pelatihans",
                "uuid",
                input.JenisPelatihanUuid!.Value,
                cancellationToken))
        {
            validationErrors["jenis_pelatihan_uuid"] = ["Jenis pelatihan tidak ditemukan."];
        }

        return validationErrors.Count == 0 ? null : validationErrors;
    }
}
