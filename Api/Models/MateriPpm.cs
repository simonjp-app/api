using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public sealed class MateriPpm
{
    public Guid Uuid { get; set; }
    public string? NomorSurat { get; set; }
    public string? NamaPemateri { get; set; }
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public string? LinkMateri { get; set; }
    public string? LinkDokumentasi { get; set; }
}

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
