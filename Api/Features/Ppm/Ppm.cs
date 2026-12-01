using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.Ppm;

public sealed class Ppm : BaseEntity
{
    public long PegawaiId { get; set; }

    public PegawaiRingkas? Pegawai { get; set; }

    public string NomorSurat { get; set; } = string.Empty;
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public int JumlahJamPelatihan { get; set; }
}
