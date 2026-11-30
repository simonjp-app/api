using System.ComponentModel.DataAnnotations;

namespace Api.Domains.MateriPpm;

public sealed class MateriPpmInput
{
    [MaxLength(255)]
    public string? NomorSurat { get; set; }

    [MaxLength(255)]
    public string? NamaPemateri { get; set; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; set; }

    [Required]
    public DateOnly? TanggalPelaksanaan { get; set; }

    [MaxLength(255)]
    public string? LinkMateri { get; set; }

    [MaxLength(255)]
    public string? LinkDokumentasi { get; set; }
}
