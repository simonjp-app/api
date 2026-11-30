using System.ComponentModel.DataAnnotations;

namespace Api.Domains.Ppm;

public sealed class PpmInput
{
    [Required]
    public Guid? PegawaiUuid { get; set; }

    [Required, MaxLength(255)]
    public string? NomorSurat { get; set; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; set; }

    [Required]
    public DateOnly? TanggalPelaksanaan { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? JumlahJamPelatihan { get; set; }
}
