using Api.Features.Pegawai;

namespace Api.Common.Dtos;

public sealed class PegawaiRingkasDto
{
    public Guid Uuid { get; init; }
    public string Nip { get; init; } = string.Empty;
    public string Nama { get; init; } = string.Empty;
}

public static class PegawaiRingkasDtoMapping
{
    public static PegawaiRingkasDto? ToDto(this PegawaiRingkas? pegawai)
    {
        return pegawai is null
            ? null
            : new PegawaiRingkasDto
            {
                Uuid = pegawai.Uuid,
                Nip = pegawai.Nip,
                Nama = pegawai.Nama,
            };
    }
}
