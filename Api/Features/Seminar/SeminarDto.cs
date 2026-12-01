using System.ComponentModel.DataAnnotations;
using Api.Common.Dtos;

namespace Api.Features.Seminar;

public sealed class SeminarRequest
{
    public Guid PegawaiUuid { get; set; }

    [Required, MaxLength(255)]
    public string MateriPengembangan { get; set; } = string.Empty;

    public DateOnly TanggalPelaksanaan { get; set; }

    [Range(1, int.MaxValue)]
    public int JumlahJam { get; set; }

    [MaxLength(255)]
    public string? Filename { get; set; }
}

public sealed class SeminarResponse
{
    public Guid Uuid { get; init; }
    public Guid PegawaiUuid { get; init; }
    public PegawaiRingkasDto? Pegawai { get; init; }
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; init; }
    public int JumlahJam { get; init; }
    public string? Filename { get; init; }
}

public static class SeminarMapping
{
    public static Seminar ToEntity(this SeminarRequest request, long pegawaiId)
    {
        var entity = new Seminar();
        request.Apply(entity, pegawaiId);
        return entity;
    }

    public static void Apply(this SeminarRequest request, Seminar entity, long pegawaiId)
    {
        entity.PegawaiId = pegawaiId;
        entity.MateriPengembangan = request.MateriPengembangan;
        entity.TanggalPelaksanaan = request.TanggalPelaksanaan;
        entity.JumlahJam = request.JumlahJam;
        entity.Filename = request.Filename;
    }

    public static SeminarResponse ToResponse(this Seminar entity)
    {
        return new SeminarResponse
        {
            Uuid = entity.Uuid,
            PegawaiUuid = entity.Pegawai?.Uuid ?? Guid.Empty,
            Pegawai = entity.Pegawai.ToDto(),
            MateriPengembangan = entity.MateriPengembangan,
            TanggalPelaksanaan = entity.TanggalPelaksanaan,
            JumlahJam = entity.JumlahJam,
            Filename = entity.Filename,
        };
    }
}
