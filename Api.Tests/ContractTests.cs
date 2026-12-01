using System.Net;
using System.Text.Json;
using Api.Common;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public sealed class ContractTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ContractTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Missing_required_field_returns_422()
    {
        var response = await _client.PostAsync("/bidang", Http.Json("{}"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);

        var error = await Http.ReadJsonAsync(response);
        Assert.Equal("Data yang diberikan tidak valid.", error.GetProperty("message").GetString());
        Assert.True(error.GetProperty("errors").TryGetProperty("bidang", out _));
    }

    [Fact]
    public async Task Jumlah_jam_below_minimum_returns_422()
    {
        var payload = JsonSerializer.Serialize(new
        {
            pegawaiUuid = MockSeed.PegawaiBudiUuid,
            materiPengembangan = "Manajemen Risiko",
            tanggalPelaksanaan = "2026-11-20",
            jumlahJam = 0,
        });

        var response = await _client.PostAsync("/belajar-mandiri", Http.Json(payload));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);

        var error = await Http.ReadJsonAsync(response);
        Assert.True(error.GetProperty("errors").TryGetProperty("jumlahJam", out _));
    }

    [Fact]
    public async Task Diklat_end_date_before_start_date_returns_422()
    {
        var payload = JsonSerializer.Serialize(new
        {
            pegawaiUuid = MockSeed.PegawaiBudiUuid,
            jenisPelatihanUuid = MockSeed.JenisPelatihanTeknisUuid,
            nomorSurat = "800/123/2026",
            materiPengembangan = "Manajemen Risiko",
            dariTanggalPelaksanaan = "2026-11-20",
            sampaiTanggalPelaksanaan = "2026-11-18",
            jumlahJamPelatihan = 24,
        });

        var response = await _client.PostAsync("/diklat", Http.Json(payload));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);

        var error = await Http.ReadJsonAsync(response);
        Assert.True(error.GetProperty("errors").TryGetProperty("sampaiTanggalPelaksanaan", out _));
    }

    [Fact]
    public async Task Unknown_pegawai_returns_422()
    {
        var payload = JsonSerializer.Serialize(new
        {
            pegawaiUuid = Guid.NewGuid(),
            materiPengembangan = "Manajemen Risiko",
            tanggalPelaksanaan = "2026-11-20",
            jumlahJam = 8,
        });

        var response = await _client.PostAsync("/coaching", Http.Json(payload));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);

        var error = await Http.ReadJsonAsync(response);
        Assert.True(error.GetProperty("errors").TryGetProperty("pegawaiUuid", out _));
    }

    [Fact]
    public async Task Unknown_uuid_returns_404()
    {
        var response = await _client.GetAsync($"/bidang/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var error = await Http.ReadJsonAsync(response);
        Assert.Equal("Data tidak ditemukan.", error.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Diklat_embeds_pegawai_and_jenis_pelatihan()
    {
        var payload = JsonSerializer.Serialize(new
        {
            pegawaiUuid = MockSeed.PegawaiBudiUuid,
            jenisPelatihanUuid = MockSeed.JenisPelatihanTeknisUuid,
            nomorSurat = "800/123/2026",
            materiPengembangan = "Manajemen Risiko",
            dariTanggalPelaksanaan = "2026-11-18",
            sampaiTanggalPelaksanaan = "2026-11-20",
            jumlahJamPelatihan = 24,
        });

        var create = await _client.PostAsync("/diklat", Http.Json(payload));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var get = await _client.GetAsync(create.Headers.Location!);
        var diklat = await Http.ReadJsonAsync(get);

        Assert.Equal(MockSeed.PegawaiBudiUuid, diklat.GetProperty("pegawaiUuid").GetGuid());
        Assert.Equal("Budi Santoso", diklat.GetProperty("pegawai").GetProperty("nama").GetString());
        Assert.Equal("199001012020011001", diklat.GetProperty("pegawai").GetProperty("nip").GetString());
        Assert.Equal(
            "Diklat Teknis",
            diklat.GetProperty("jenisPelatihan").GetProperty("jenisPelatihan").GetString());

        Assert.True(diklat.TryGetProperty("nomorSurat", out _));
        Assert.False(diklat.TryGetProperty("nomor_surat", out _));
        Assert.False(diklat.TryGetProperty("id", out _));
    }

    [Fact]
    public async Task Materi_ppm_omits_null_fields_and_can_be_updated()
    {
        var create = await _client.PostAsync(
            "/materi-ppm",
            Http.Json("""{"materiPengembangan":"Manajemen Risiko","tanggalPelaksanaan":"2026-11-20"}"""));

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var location = create.Headers.Location!;
        var created = await Http.ReadJsonAsync(await _client.GetAsync(location));

        Assert.False(created.TryGetProperty("nomorSurat", out _));
        Assert.False(created.TryGetProperty("linkMateri", out _));

        var update = await _client.PutAsync(
            location,
            Http.Json(
                """{"nomorSurat":"800/456/2026","namaPemateri":"Dr. Siti","materiPengembangan":"Manajemen Risiko","tanggalPelaksanaan":"2026-11-20","linkMateri":"https://example.com/materi.pdf"}"""));

        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        var updated = await Http.ReadJsonAsync(await _client.GetAsync(location));
        Assert.Equal("800/456/2026", updated.GetProperty("nomorSurat").GetString());
        Assert.Equal("https://example.com/materi.pdf", updated.GetProperty("linkMateri").GetString());
        Assert.False(updated.TryGetProperty("linkDokumentasi", out _));
    }
}
