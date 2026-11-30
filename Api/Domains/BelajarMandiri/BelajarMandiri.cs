using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.Domains;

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

public sealed class BelajarMandiriInput
{
    [Required]
    public Guid? PegawaiUuid { get; set; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; set; }

    [Required]
    public DateOnly? TanggalPelaksanaan { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? JumlahJam { get; set; }

    [MaxLength(255)]
    public string? Filename { get; set; }
}
