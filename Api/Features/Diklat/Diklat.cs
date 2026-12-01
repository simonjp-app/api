using Api.Common;
using Api.Features.Pegawai;
using JenisPelatihanEntity = Api.Features.JenisPelatihan.JenisPelatihan;

namespace Api.Features.Diklat;

public sealed class Diklat : BaseEntity
{
    public long PegawaiId { get; set; }

    public PegawaiRingkas? Pegawai { get; set; }

    public long JenisPelatihanId { get; set; }

    public JenisPelatihanEntity? JenisPelatihan { get; set; }

    public string NomorSurat { get; set; } = string.Empty;
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly DariTanggalPelaksanaan { get; set; }
    public DateOnly SampaiTanggalPelaksanaan { get; set; }
    public int JumlahJamPelatihan { get; set; }
    public string? Filename { get; set; }
}
