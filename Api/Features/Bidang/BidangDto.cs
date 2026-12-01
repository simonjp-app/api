using System.ComponentModel.DataAnnotations;

namespace Api.Features.Bidang;

public sealed class BidangRequest
{
    [Required, MaxLength(255)]
    public string Bidang { get; set; } = string.Empty;
}

public sealed class BidangResponse
{
    public Guid Uuid { get; init; }
    public string Bidang { get; init; } = string.Empty;
}

public static class BidangMapping
{
    public static Bidang ToEntity(this BidangRequest request)
    {
        var entity = new Bidang();
        request.Apply(entity);
        return entity;
    }

    public static void Apply(this BidangRequest request, Bidang entity)
    {
        entity.NamaBidang = request.Bidang;
    }

    public static BidangResponse ToResponse(this Bidang entity)
    {
        return new BidangResponse
        {
            Uuid = entity.Uuid,
            Bidang = entity.NamaBidang,
        };
    }
}
