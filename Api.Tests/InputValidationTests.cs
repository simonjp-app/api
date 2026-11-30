using System.Text.Json;
using Api.Domains.BelajarMandiri;
using Api.Domains.Bidang;
using Api.Domains.Diklat;
using Api.Domains.MateriPpm;
using Api.Domains.Pegawai;
using Api.Shared;

namespace Api.Tests;

public class InputValidationTests
{
    [Fact]
    public void Validate_ReturnsNull_WhenInputIsValid()
    {
        var input = new BidangInput { Bidang = "Sekretariat" };

        Assert.Null(InputValidation.Validate(input));
    }

    [Fact]
    public void Validate_UsesSnakeCaseFieldNames()
    {
        var errors = InputValidation.Validate(new BidangInput());

        Assert.NotNull(errors);
        Assert.True(errors.ContainsKey("bidang"));
    }

    [Fact]
    public void Validate_RejectsOutOfRangeJam()
    {
        var errors = InputValidation.Validate(new BelajarMandiriInput
        {
            PegawaiUuid = Guid.NewGuid(),
            MateriPengembangan = "Manajemen Risiko",
            TanggalPelaksanaan = new DateOnly(2026, 11, 20),
            JumlahJam = 0
        });

        Assert.NotNull(errors);
        Assert.True(errors.ContainsKey("jumlah_jam"));
    }

    [Fact]
    public void Validate_RejectsTextLongerThanColumn()
    {
        var errors = InputValidation.Validate(new MateriPpmInput
        {
            MateriPengembangan = new string('a', 256),
            TanggalPelaksanaan = new DateOnly(2026, 11, 20)
        });

        Assert.NotNull(errors);
        Assert.True(errors.ContainsKey("materi_pengembangan"));
    }

    [Fact]
    public void Serializer_UsesContractFieldNames()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        var pegawaiUuid = Guid.NewGuid();
        var json = JsonSerializer.Serialize(new BelajarMandiri
        {
            Uuid = Guid.NewGuid(),
            PegawaiId = 1,
            Pegawai = new PegawaiRingkas
            {
                Id = 1,
                Uuid = pegawaiUuid,
                Nip = "199001012020011001",
                Nama = "Budi Santoso"
            },
            MateriPengembangan = "Manajemen Risiko",
            TanggalPelaksanaan = new DateOnly(2026, 11, 20),
            JumlahJam = 8
        }, options);

        Assert.Contains($"\"pegawai_uuid\":\"{pegawaiUuid}\"", json);
        Assert.Contains("\"materi_pengembangan\"", json);
        Assert.Contains("\"tanggal_pelaksanaan\":\"2026-11-20\"", json);
        Assert.Contains("\"jumlah_jam\":8", json);
        Assert.DoesNotContain("\"id\"", json);
        Assert.DoesNotContain("\"pegawai_id\"", json);
        Assert.DoesNotContain("\"created_at\"", json);
    }
}
