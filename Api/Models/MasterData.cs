using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Models;

public sealed class Bidang : IEntity
{
    public Guid Uuid { get; init; }

    [JsonPropertyName("bidang")]
    public string NamaBidang { get; init; } = string.Empty;
}

public sealed class BidangInput
{
    [Required, MaxLength(255)]
    public string? Bidang { get; init; }
}

public sealed class JenisPelatihan : IEntity
{
    public Guid Uuid { get; init; }

    [JsonPropertyName("jenis_pelatihan")]
    public string NamaJenisPelatihan { get; init; } = string.Empty;
}

public sealed class JenisPelatihanInput
{
    [Required, MaxLength(255)]
    public string? JenisPelatihan { get; init; }
}

public sealed class PangkatGolongan : IEntity
{
    public Guid Uuid { get; init; }
    public string Jenjang { get; init; } = string.Empty;
    public string Pangkat { get; init; } = string.Empty;
    public string Golongan { get; init; } = string.Empty;
    public string Ruang { get; init; } = string.Empty;
}

public sealed class PangkatGolonganInput
{
    [Required, MaxLength(255)]
    public string? Jenjang { get; init; }

    [Required, MaxLength(255)]
    public string? Pangkat { get; init; }

    [Required, MaxLength(255)]
    public string? Golongan { get; init; }

    [Required, MaxLength(255)]
    public string? Ruang { get; init; }
}
