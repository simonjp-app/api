namespace Api.Models;

public interface IEntity
{
    Guid Uuid { get; }
}

public sealed class PegawaiRingkas
{
    public Guid Uuid { get; init; }
    public string Nip { get; init; } = string.Empty;
    public string Nama { get; init; } = string.Empty;
}

public sealed class JenisPelatihanRingkas
{
    public Guid Uuid { get; init; }
    public string JenisPelatihan { get; init; } = string.Empty;
}
