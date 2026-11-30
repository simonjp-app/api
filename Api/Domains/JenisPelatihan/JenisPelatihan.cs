using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.Domains;

public sealed class JenisPelatihan
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }

    [Column("jenis_pelatihan")]
    [JsonPropertyName("jenis_pelatihan")]
    public string NamaJenisPelatihan { get; set; } = string.Empty;
}

public sealed class JenisPelatihanInput
{
    [Required, MaxLength(255)]
    public string? JenisPelatihan { get; set; }
}
