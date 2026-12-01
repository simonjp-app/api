using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Api.Common;

namespace Api.Features.JenisPelatihan;

public sealed class JenisPelatihan : BaseEntity
{
    [Column("jenis_pelatihan")]
    [JsonPropertyName("jenis_pelatihan")]
    public string NamaJenisPelatihan { get; set; } = string.Empty;
}
