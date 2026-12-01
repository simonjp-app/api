using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.BelajarMandiri;

public sealed class BelajarMandiri : BaseEntity
{
    public long PegawaiId { get; set; }

    public PegawaiRingkas? Pegawai { get; set; }

    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public int JumlahJam { get; set; }
    public string? Filename { get; set; }
}
