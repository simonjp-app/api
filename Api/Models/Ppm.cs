using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public sealed class Ppm : IEntity
{
    public Guid Uuid { get; set; }
    public Guid PegawaiUuid { get; set; }
    public PegawaiRingkas? Pegawai { get; set; }
    public string NomorSurat { get; set; } = string.Empty;
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public int JumlahJamPelatihan { get; set; }
}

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

public sealed class MateriPpm : IEntity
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
