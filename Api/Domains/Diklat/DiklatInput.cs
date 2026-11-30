using System.ComponentModel.DataAnnotations;

namespace Api.Domains.Diklat;

public sealed class DiklatInput
{
    [Required]
    public Guid? PegawaiUuid { get; set; }

    [Required]
    public Guid? JenisPelatihanUuid { get; set; }

    [Required, MaxLength(255)]
    public string? NomorSurat { get; set; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; set; }

    [Required]
    public DateOnly? DariTanggalPelaksanaan { get; set; }

    [Required]
    public DateOnly? SampaiTanggalPelaksanaan { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int? JumlahJamPelatihan { get; set; }

    [MaxLength(255)]
    public string? Filename { get; set; }
}
