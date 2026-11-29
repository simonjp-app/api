using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public class PelatihanRecord : IEntity
{
    public Guid Uuid { get; set; }
    public Guid PegawaiUuid { get; set; }
    public PegawaiRingkas? Pegawai { get; set; }
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public int JumlahJam { get; set; }
    public string? Filename { get; set; }
}

public sealed class BelajarMandiri : PelatihanRecord
{
}

public sealed class Coaching : PelatihanRecord
{
}

public sealed class Lc : PelatihanRecord
{
}

public sealed class Mentoring : PelatihanRecord
{
}

public sealed class Seminar : PelatihanRecord
{
}

public sealed class Webinar : PelatihanRecord
{
}

public sealed class Workshop : PelatihanRecord
{
}

public sealed class PelatihanInput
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
