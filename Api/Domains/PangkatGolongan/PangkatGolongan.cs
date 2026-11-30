using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Domains.PangkatGolongan;

public sealed class PangkatGolongan
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }
    public string Jenjang { get; set; } = string.Empty;
    public string Pangkat { get; set; } = string.Empty;
    public string Golongan { get; set; } = string.Empty;
    public string Ruang { get; set; } = string.Empty;
}
