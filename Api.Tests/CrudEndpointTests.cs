using System.Net;
using System.Text.Json;
using Api.Common;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public sealed class CrudEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CrudEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    public static TheoryData<string, string> Resources => new()
    {
        { "bidang", """{"bidang":"Sekretariat"}""" },
        { "jenis-pelatihan", """{"jenisPelatihan":"Diklat Teknis" }""" },
        {
            "pangkat-golongan",
            """{"jenjang":"Ahli Muda","pangkat":"Penata Muda","golongan":"III","ruang":"a"}"""
        },
        {
            "belajar-mandiri",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJam = 8,
                filename = "sertifikat.pdf",
            })
        },
        {
            "coaching",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJam = 8,
            })
        },
        {
            "lc",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJam = 8,
            })
        },
        {
            "mentoring",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJam = 8,
            })
        },
        {
            "seminar",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJam = 8,
            })
        },
        {
            "webinar",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJam = 8,
            })
        },
        {
            "workshop",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJam = 8,
            })
        },
        {
            "ppm",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                nomorSurat = "800/456/2026",
                materiPengembangan = "Manajemen Risiko",
                tanggalPelaksanaan = "2026-11-20",
                jumlahJamPelatihan = 8,
            })
        },
        {
            "diklat",
            JsonSerializer.Serialize(new
            {
                pegawaiUuid = MockSeed.PegawaiBudiUuid,
                jenisPelatihanUuid = MockSeed.JenisPelatihanTeknisUuid,
                nomorSurat = "800/123/2026",
                materiPengembangan = "Manajemen Risiko",
                dariTanggalPelaksanaan = "2026-11-18",
                sampaiTanggalPelaksanaan = "2026-11-20",
                jumlahJamPelatihan = 24,
                filename = "sertifikat-diklat.pdf",
            })
        },
        {
            "materi-ppm",
            """{"nomorSurat":"800/456/2026","namaPemateri":"Dr. Siti","materiPengembangan":"Manajemen Risiko","tanggalPelaksanaan":"2026-11-20","linkMateri":"https://example.com/materi.pdf","linkDokumentasi":"https://example.com/dokumentasi"}"""
        },
    };

    [Theory]
    [MemberData(nameof(Resources))]
    public async Task Crud_lifecycle_works(string path, string payload)
    {
        var create = await _client.PostAsync(path, Http.Json(payload));

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        Assert.NotNull(create.Headers.Location);
        Assert.Empty(await create.Content.ReadAsByteArrayAsync());

        var location = create.Headers.Location!;
        var uuid = Http.UuidFrom(location);

        var get = await _client.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var detail = await Http.ReadJsonAsync(get);
        Assert.Equal(uuid, detail.GetProperty("uuid").GetGuid());
        Assert.False(detail.TryGetProperty("id", out _));

        var list = await _client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);

        var listJson = await Http.ReadJsonAsync(list);
        Assert.Contains(
            listJson.EnumerateArray(),
            item => item.GetProperty("uuid").GetGuid() == uuid);

        var update = await _client.PutAsync(location, Http.Json(payload));
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.Empty(await update.Content.ReadAsByteArrayAsync());

        var delete = await _client.DeleteAsync(location);
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Empty(await delete.Content.ReadAsByteArrayAsync());

        var afterDelete = await _client.GetAsync(location);
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);

        var error = await Http.ReadJsonAsync(afterDelete);
        Assert.False(string.IsNullOrWhiteSpace(error.GetProperty("message").GetString()));
    }
}
