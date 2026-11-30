using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.Domains;

public sealed class Diklat
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }

    [JsonIgnore]
    public long PegawaiId { get; set; }

    [NotMapped]
    public Guid PegawaiUuid => Pegawai?.Uuid ?? Guid.Empty;

    public PegawaiRingkas? Pegawai { get; set; }

    [JsonIgnore]
    public long JenisPelatihanId { get; set; }

    [NotMapped]
    public Guid JenisPelatihanUuid => JenisPelatihan?.Uuid ?? Guid.Empty;

    public JenisPelatihan? JenisPelatihan { get; set; }

    public string NomorSurat { get; set; } = string.Empty;
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly DariTanggalPelaksanaan { get; set; }
    public DateOnly SampaiTanggalPelaksanaan { get; set; }
    public int JumlahJamPelatihan { get; set; }
    public string? Filename { get; set; }
}
