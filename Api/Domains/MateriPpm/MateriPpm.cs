using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Api.Domains.MateriPpm;

public sealed class MateriPpm
{
    [JsonIgnore]
    public long Id { get; set; }

    public Guid Uuid { get; set; }
    public string? NomorSurat { get; set; }
    public string? NamaPemateri { get; set; }
    public string MateriPengembangan { get; set; } = string.Empty;
    public DateOnly TanggalPelaksanaan { get; set; }
    public string? LinkMateri { get; set; }
    public string? LinkDokumentasi { get; set; }
}
