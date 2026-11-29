using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public sealed class Ppm : IEntity
{
    public Guid Uuid { get; init; }
    public Guid PegawaiUuid { get; init; }
    public PegawaiRingkas? Pegawai { get; init; }
    public string NomorSurat { get; init; } = string.Empty;
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; init; }
    public int JumlahJamPelatihan { get; init; }
}

public sealed class PpmInput
{
    [Required]
    public Guid? PegawaiUuid { get; init; }

    [Required, MaxLength(255)]
    public string? NomorSurat { get; init; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; init; }

    [Required]
    public DateOnly? TanggalPelaksanaan { get; init; }

    [Required, Range(1, int.MaxValue)]
    public int? JumlahJamPelatihan { get; init; }
}

public sealed class MateriPpm : IEntity
{
    public Guid Uuid { get; init; }
    public string? NomorSurat { get; init; }
    public string? NamaPemateri { get; init; }
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; init; }
    public string? LinkMateri { get; init; }
    public string? LinkDokumentasi { get; init; }
}

public sealed class MateriPpmInput
{
    [MaxLength(255)]
    public string? NomorSurat { get; init; }

    [MaxLength(255)]
    public string? NamaPemateri { get; init; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; init; }

    [Required]
    public DateOnly? TanggalPelaksanaan { get; init; }

    [MaxLength(255)]
    public string? LinkMateri { get; init; }

    [MaxLength(255)]
    public string? LinkDokumentasi { get; init; }
}
