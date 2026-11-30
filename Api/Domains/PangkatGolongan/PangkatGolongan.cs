using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Domains;

public sealed class PangkatGolongan
{
    [JsonIgnore]
    public long Id { get; set; }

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
