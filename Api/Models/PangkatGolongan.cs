using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public sealed class PangkatGolongan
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
