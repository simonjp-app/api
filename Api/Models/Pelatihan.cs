using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public class PelatihanRecord : IEntity
{
    public Guid Uuid { get; init; }
    public Guid PegawaiUuid { get; init; }
    public PegawaiRingkas? Pegawai { get; init; }
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; init; }
    public int JumlahJam { get; init; }
    public string? Filename { get; init; }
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
    public Guid? PegawaiUuid { get; init; }

    [Required, MaxLength(255)]
    public string? MateriPengembangan { get; init; }

    [Required]
    public DateOnly? TanggalPelaksanaan { get; init; }

    [Required, Range(1, int.MaxValue)]
    public int? JumlahJam { get; init; }

    [MaxLength(255)]
    public string? Filename { get; init; }
}
