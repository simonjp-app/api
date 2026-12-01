using Api.Features.JenisPelatihan;
using Api.Features.Pegawai;
using Microsoft.Extensions.DependencyInjection;

namespace Api.Common;

public static class MockSeed
{
    public static readonly Guid PegawaiBudiUuid = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d");
    public static readonly Guid PegawaiSitiUuid = Guid.Parse("2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e");
    public static readonly Guid JenisPelatihanTeknisUuid = Guid.Parse("7c8d9e0f-1a2b-4c3d-9e4f-5a6b7c8d9e0f");
    public static readonly Guid JenisPelatihanManajerialUuid = Guid.Parse("8d9e0f1a-2b3c-4d4e-8f5a-6b7c8d9e0f1a");

    public static void Apply(IServiceProvider services)
    {
        var pegawai = services.GetRequiredService<InMemoryStore<PegawaiRingkas>>();
        pegawai.Add(new PegawaiRingkas
        {
            Uuid = PegawaiBudiUuid,
            Nip = "199001012020011001",
            Nama = "Budi Santoso",
        });
        pegawai.Add(new PegawaiRingkas
        {
            Uuid = PegawaiSitiUuid,
            Nip = "199202022021012002",
            Nama = "Siti Aminah",
        });

        var jenisPelatihan = services.GetRequiredService<InMemoryStore<JenisPelatihan>>();
        jenisPelatihan.Add(new JenisPelatihan
        {
            Uuid = JenisPelatihanTeknisUuid,
            NamaJenisPelatihan = "Diklat Teknis",
        });
        jenisPelatihan.Add(new JenisPelatihan
        {
            Uuid = JenisPelatihanManajerialUuid,
            NamaJenisPelatihan = "Diklat Manajerial",
        });
    }
}
