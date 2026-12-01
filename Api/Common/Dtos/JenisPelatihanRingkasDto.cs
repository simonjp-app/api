using JenisPelatihanEntity = Api.Features.JenisPelatihan.JenisPelatihan;

namespace Api.Common.Dtos;

public sealed class JenisPelatihanRingkasDto
{
    public Guid Uuid { get; init; }
    public string JenisPelatihan { get; init; } = string.Empty;
}

public static class JenisPelatihanRingkasDtoMapping
{
    public static JenisPelatihanRingkasDto? ToDto(this JenisPelatihanEntity? jenisPelatihan)
    {
        return jenisPelatihan is null
            ? null
            : new JenisPelatihanRingkasDto
            {
                Uuid = jenisPelatihan.Uuid,
                JenisPelatihan = jenisPelatihan.NamaJenisPelatihan,
            };
    }
}
