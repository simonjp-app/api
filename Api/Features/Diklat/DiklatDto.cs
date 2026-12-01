using System.ComponentModel.DataAnnotations;
using Api.Common.Dtos;

namespace Api.Features.Diklat;

public sealed class DiklatRequest : IValidatableObject
{
    public Guid PegawaiUuid { get; set; }
    public Guid JenisPelatihanUuid { get; set; }

    [Required, MaxLength(255)]
    public string NomorSurat { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string MateriPengembangan { get; set; } = string.Empty;

    public DateOnly DariTanggalPelaksanaan { get; set; }
    public DateOnly SampaiTanggalPelaksanaan { get; set; }

    [Range(1, int.MaxValue)]
    public int JumlahJamPelatihan { get; set; }

    [MaxLength(255)]
    public string? Filename { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SampaiTanggalPelaksanaan < DariTanggalPelaksanaan)
        {
            yield return new ValidationResult(
                "sampaiTanggalPelaksanaan tidak boleh lebih awal dari dariTanggalPelaksanaan.",
                [nameof(SampaiTanggalPelaksanaan)]);
        }
    }
}

public sealed class DiklatResponse
{
    public Guid Uuid { get; init; }
    public Guid PegawaiUuid { get; init; }
    public PegawaiRingkasDto? Pegawai { get; init; }
    public Guid JenisPelatihanUuid { get; init; }
    public JenisPelatihanRingkasDto? JenisPelatihan { get; init; }
    public string NomorSurat { get; init; } = string.Empty;
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly DariTanggalPelaksanaan { get; init; }
    public DateOnly SampaiTanggalPelaksanaan { get; init; }
    public int JumlahJamPelatihan { get; init; }
    public string? Filename { get; init; }
}

public static class DiklatMapping
{
    public static Diklat ToEntity(this DiklatRequest request, long pegawaiId, long jenisPelatihanId)
    {
        var entity = new Diklat();
        request.Apply(entity, pegawaiId, jenisPelatihanId);
        return entity;
    }

    public static void Apply(this DiklatRequest request, Diklat entity, long pegawaiId, long jenisPelatihanId)
    {
        entity.PegawaiId = pegawaiId;
        entity.JenisPelatihanId = jenisPelatihanId;
        entity.NomorSurat = request.NomorSurat;
        entity.MateriPengembangan = request.MateriPengembangan;
        entity.DariTanggalPelaksanaan = request.DariTanggalPelaksanaan;
        entity.SampaiTanggalPelaksanaan = request.SampaiTanggalPelaksanaan;
        entity.JumlahJamPelatihan = request.JumlahJamPelatihan;
        entity.Filename = request.Filename;
    }

    public static DiklatResponse ToResponse(this Diklat entity)
    {
        return new DiklatResponse
        {
            Uuid = entity.Uuid,
            PegawaiUuid = entity.Pegawai?.Uuid ?? Guid.Empty,
            Pegawai = entity.Pegawai.ToDto(),
            JenisPelatihanUuid = entity.JenisPelatihan?.Uuid ?? Guid.Empty,
            JenisPelatihan = entity.JenisPelatihan.ToDto(),
            NomorSurat = entity.NomorSurat,
            MateriPengembangan = entity.MateriPengembangan,
            DariTanggalPelaksanaan = entity.DariTanggalPelaksanaan,
            SampaiTanggalPelaksanaan = entity.SampaiTanggalPelaksanaan,
            JumlahJamPelatihan = entity.JumlahJamPelatihan,
            Filename = entity.Filename,
        };
    }
}
