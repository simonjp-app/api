using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.Domains.JenisPelatihan;

public sealed class JenisPelatihan
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }

    [Column("jenis_pelatihan")]
    [JsonPropertyName("jenis_pelatihan")]
    public string NamaJenisPelatihan { get; set; } = string.Empty;
}
