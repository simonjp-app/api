using System.ComponentModel.DataAnnotations;

namespace Api.Domains;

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
