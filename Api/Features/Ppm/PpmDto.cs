using System.ComponentModel.DataAnnotations;
using Api.Common.Dtos;

namespace Api.Features.Ppm;

public sealed class PpmRequest
{
    public Guid PegawaiUuid { get; set; }

    [Required, MaxLength(255)]
    public string NomorSurat { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string MateriPengembangan { get; set; } = string.Empty;

    public DateOnly TanggalPelaksanaan { get; set; }

    [Range(1, int.MaxValue)]
    public int JumlahJamPelatihan { get; set; }
}

public sealed class PpmResponse
{
    public Guid Uuid { get; init; }
    public Guid PegawaiUuid { get; init; }
    public PegawaiRingkasDto? Pegawai { get; init; }
    public string NomorSurat { get; init; } = string.Empty;
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; init; }
    public int JumlahJamPelatihan { get; init; }
}

public static class PpmMapping
{
    public static Ppm ToEntity(this PpmRequest request, long pegawaiId)
    {
        var entity = new Ppm();
        request.Apply(entity, pegawaiId);
        return entity;
    }

    public static void Apply(this PpmRequest request, Ppm entity, long pegawaiId)
    {
        entity.PegawaiId = pegawaiId;
        entity.NomorSurat = request.NomorSurat;
        entity.MateriPengembangan = request.MateriPengembangan;
        entity.TanggalPelaksanaan = request.TanggalPelaksanaan;
        entity.JumlahJamPelatihan = request.JumlahJamPelatihan;
    }

    public static PpmResponse ToResponse(this Ppm entity)
    {
        return new PpmResponse
        {
            Uuid = entity.Uuid,
            PegawaiUuid = entity.Pegawai?.Uuid ?? Guid.Empty,
            Pegawai = entity.Pegawai.ToDto(),
            NomorSurat = entity.NomorSurat,
            MateriPengembangan = entity.MateriPengembangan,
            TanggalPelaksanaan = entity.TanggalPelaksanaan,
            JumlahJamPelatihan = entity.JumlahJamPelatihan,
        };
    }
}
