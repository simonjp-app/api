namespace Api.Models;

public interface IEntity
{
    Guid Uuid { get; }
}

public sealed class PegawaiRingkas
{
    public Guid Uuid { get; set; }
    public string Nip { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
}

public sealed class JenisPelatihanRingkas : IEntity
{
    public Guid Uuid { get; set; }
    public string JenisPelatihan { get; set; } = string.Empty;
}
