using System.ComponentModel.DataAnnotations;

namespace Api.Features.MateriPpm;

public sealed class MateriPpmRequest
{
    [MaxLength(255)]
    public string? NomorSurat { get; set; }

    [MaxLength(255)]
    public string? NamaPemateri { get; set; }

    [Required, MaxLength(255)]
    public string MateriPengembangan { get; set; } = string.Empty;

    public DateOnly TanggalPelaksanaan { get; set; }

    [MaxLength(255)]
    public string? LinkMateri { get; set; }

    [MaxLength(255)]
    public string? LinkDokumentasi { get; set; }
}

public sealed class MateriPpmResponse
{
    public Guid Uuid { get; init; }
    public string? NomorSurat { get; init; }
    public string? NamaPemateri { get; init; }
    public string MateriPengembangan { get; init; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; init; }
    public string? LinkMateri { get; init; }
    public string? LinkDokumentasi { get; init; }
}

public static class MateriPpmMapping
{
    public static MateriPpm ToEntity(this MateriPpmRequest request)
    {
        var entity = new MateriPpm();
        request.Apply(entity);
        return entity;
    }

    public static void Apply(this MateriPpmRequest request, MateriPpm entity)
    {
        entity.NomorSurat = request.NomorSurat;
        entity.NamaPemateri = request.NamaPemateri;
        entity.MateriPengembangan = request.MateriPengembangan;
        entity.TanggalPelaksanaan = request.TanggalPelaksanaan;
        entity.LinkMateri = request.LinkMateri;
        entity.LinkDokumentasi = request.LinkDokumentasi;
    }

    public static MateriPpmResponse ToResponse(this MateriPpm entity)
    {
        return new MateriPpmResponse
        {
            Uuid = entity.Uuid,
            NomorSurat = entity.NomorSurat,
            NamaPemateri = entity.NamaPemateri,
            MateriPengembangan = entity.MateriPengembangan,
            TanggalPelaksanaan = entity.TanggalPelaksanaan,
            LinkMateri = entity.LinkMateri,
            LinkDokumentasi = entity.LinkDokumentasi,
        };
    }
}
