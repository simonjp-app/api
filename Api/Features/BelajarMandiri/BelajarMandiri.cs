using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Api.Common;
using Api.Features.Pegawai;

namespace Api.Features.BelajarMandiri;

public sealed class BelajarMandiri : BaseEntity
{
    [JsonIgnore]
    public long PegawaiId { get; set; }

    [NotMapped]
    public Guid PegawaiUuid => Pegawai?.Uuid ?? Guid.Empty;

    public PegawaiRingkas? Pegawai { get; set; }

    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public int JumlahJam { get; set; }
    public string? Filename { get; set; }
}
