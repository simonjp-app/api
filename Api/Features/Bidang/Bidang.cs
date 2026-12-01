using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Api.Common;

namespace Api.Features.Bidang;

public sealed class Bidang : BaseEntity
{
    [Column("bidang")]
    [JsonPropertyName("bidang")]
    public string NamaBidang { get; set; } = string.Empty;
}
