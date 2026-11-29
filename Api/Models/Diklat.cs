using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public sealed class Diklat : IEntity
{
    public Guid Uuid { get; set; }
    public Guid PegawaiUuid { get; set; }
    public PegawaiRingkas? Pegawai { get; set; }
    public Guid JenisPelatihanUuid { get; set; }
    public JenisPelatihanRingkas? JenisPelatihan { get; set; }
    public string NomorSurat { get; set; } = string.Empty;
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly DariTanggalPelaksanaan { get; set; }
    public DateOnly SampaiTanggalPelaksanaan { get; set; }
    public int JumlahJamPelatihan { get; set; }
    public string? Filename { get; set; }
}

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
