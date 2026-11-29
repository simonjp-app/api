using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public sealed class Diklat : IEntity
{
    public Guid Uuid { get; init; }
    public Guid PegawaiUuid { get; init; }
    public PegawaiRingkas? Pegawai { get; init; }
    public Guid JenisPelatihanUuid { get; init; }
    public JenisPelatihanRingkas? JenisPelatihan { get; init; }
    public string NomorSurat { get; init; } = string.Empty;
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly DariTanggalPelaksanaan { get; init; }
    public DateOnly SampaiTanggalPelaksanaan { get; init; }
    public int JumlahJamPelatihan { get; init; }
    public string? Filename { get; init; }
}

public sealed class DiklatInput
{
    [Required]
    public Guid? PegawaiUuid { get; init; }

    [Required]
    public Guid? JenisPelatihanUuid { get; init; }

    [Required, MaxLength(255)]
    public string? NomorSurat { get; init; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; init; }

    [Required]
    public DateOnly? DariTanggalPelaksanaan { get; init; }

    [Required]
    public DateOnly? SampaiTanggalPelaksanaan { get; init; }

    [Required, Range(1, int.MaxValue)]
    public int? JumlahJamPelatihan { get; init; }

    [MaxLength(255)]
    public string? Filename { get; init; }
}
