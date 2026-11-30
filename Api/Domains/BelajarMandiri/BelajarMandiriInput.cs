using System.ComponentModel.DataAnnotations;

namespace Api.Domains.BelajarMandiri;

public sealed class BelajarMandiriInput
{
    [Required]
    public Guid? PegawaiUuid { get; set; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; set; }

    [Required]
    public DateOnly? TanggalPelaksanaan { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? JumlahJam { get; set; }

    [MaxLength(255)]
    public string? Filename { get; set; }
}
