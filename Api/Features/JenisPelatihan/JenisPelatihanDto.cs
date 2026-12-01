using System.ComponentModel.DataAnnotations;

namespace Api.Features.JenisPelatihan;

public sealed class JenisPelatihanRequest
{
    [Required, MaxLength(255)]
    public string JenisPelatihan { get; set; } = string.Empty;
}

public sealed class JenisPelatihanResponse
{
    public Guid Uuid { get; init; }
    public string JenisPelatihan { get; init; } = string.Empty;
}

public static class JenisPelatihanMapping
{
    public static JenisPelatihan ToEntity(this JenisPelatihanRequest request)
    {
        var entity = new JenisPelatihan();
        request.Apply(entity);
        return entity;
    }

    public static void Apply(this JenisPelatihanRequest request, JenisPelatihan entity)
    {
        entity.NamaJenisPelatihan = request.JenisPelatihan;
    }

    public static JenisPelatihanResponse ToResponse(this JenisPelatihan entity)
    {
        return new JenisPelatihanResponse
        {
            Uuid = entity.Uuid,
            JenisPelatihan = entity.NamaJenisPelatihan,
        };
    }
}
