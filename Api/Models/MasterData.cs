using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.Models;

public sealed class Bidang : IEntity
{
    public Guid Uuid { get; set; }

    [Column("bidang")]
    [JsonPropertyName("bidang")]
    public string NamaBidang { get; set; } = string.Empty;
}

public sealed class BidangInput
{
    [Required, MaxLength(255)]
    public string? Bidang { get; set; }
}

public sealed class JenisPelatihanInput
{
    [Required, MaxLength(255)]
    public string? JenisPelatihan { get; set; }
}

public sealed class PangkatGolongan : IEntity
{
    public Guid Uuid { get; set; }
    public string Jenjang { get; set; } = string.Empty;
    public string Pangkat { get; set; } = string.Empty;
    public string Golongan { get; set; } = string.Empty;
    public string Ruang { get; set; } = string.Empty;
}

public sealed class PangkatGolonganInput
{
    [Required, MaxLength(255)]
    public string? Jenjang { get; set; }

    [Required, MaxLength(255)]
    public string? Pangkat { get; set; }

    [Required, MaxLength(255)]
    public string? Golongan { get; set; }

    [Required, MaxLength(255)]
    public string? Ruang { get; set; }
}
