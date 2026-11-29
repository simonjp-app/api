using System.Text.Json;
using Api.Endpoints;
using Api.Models;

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

        var json = JsonSerializer.Serialize(new BelajarMandiri
        {
            Uuid = Guid.NewGuid(),
            PegawaiUuid = Guid.NewGuid(),
            MateriPengembangan = "Manajemen Risiko",
            TanggalPelaksanaan = new DateOnly(2026, 11, 20),
            JumlahJam = 8
        }, options);

        Assert.Contains("\"pegawai_uuid\"", json);
        Assert.Contains("\"materi_pengembangan\"", json);
        Assert.Contains("\"tanggal_pelaksanaan\":\"2026-11-20\"", json);
        Assert.Contains("\"jumlah_jam\":8", json);
        Assert.DoesNotContain("\"created_at\"", json);
    }
}
