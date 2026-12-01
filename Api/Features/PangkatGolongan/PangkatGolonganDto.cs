using System.ComponentModel.DataAnnotations;

namespace Api.Features.PangkatGolongan;

public sealed class PangkatGolonganRequest
{
    [Required, MaxLength(255)]
    public string Jenjang { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Pangkat { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Golongan { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Ruang { get; set; } = string.Empty;
}

public sealed class PangkatGolonganResponse
{
    public Guid Uuid { get; init; }
    public string Jenjang { get; init; } = string.Empty;
    public string Pangkat { get; init; } = string.Empty;
    public string Golongan { get; init; } = string.Empty;
    public string Ruang { get; init; } = string.Empty;
}

public static class PangkatGolonganMapping
{
    public static PangkatGolongan ToEntity(this PangkatGolonganRequest request)
    {
        var entity = new PangkatGolongan();
        request.Apply(entity);
        return entity;
    }

    public static void Apply(this PangkatGolonganRequest request, PangkatGolongan entity)
    {
        entity.Jenjang = request.Jenjang;
        entity.Pangkat = request.Pangkat;
        entity.Golongan = request.Golongan;
        entity.Ruang = request.Ruang;
    }

    public static PangkatGolonganResponse ToResponse(this PangkatGolongan entity)
    {
        return new PangkatGolonganResponse
        {
            Uuid = entity.Uuid,
            Jenjang = entity.Jenjang,
            Pangkat = entity.Pangkat,
            Golongan = entity.Golongan,
            Ruang = entity.Ruang,
        };
    }
}
