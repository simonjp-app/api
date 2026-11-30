using System.Text.Json.Serialization;

namespace Api.Domains.Pegawai;

public sealed class PegawaiRingkas
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }
    public string Nip { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
}
