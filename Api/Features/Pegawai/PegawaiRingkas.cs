
using Api.Common;
namespace Api.Features.Pegawai;

public sealed class PegawaiRingkas : BaseEntity
{
    public string Nip { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
}
