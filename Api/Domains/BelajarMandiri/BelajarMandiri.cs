using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Api.Domains.Pegawai;

namespace Api.Domains.BelajarMandiri;

public sealed class BelajarMandiri
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }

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
