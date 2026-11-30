using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.Domains.Bidang;

public sealed class Bidang
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }

    [Column("bidang")]
    [JsonPropertyName("bidang")]
    public string NamaBidang { get; set; } = string.Empty;
}
